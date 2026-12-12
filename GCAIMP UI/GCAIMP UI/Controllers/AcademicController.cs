using System.Text.RegularExpressions;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 1 (System Admin): programs, courses, course offerings and their teaching assistants.
/// Writes go through the Milestone 2 procedures; EF Core is used only for lists and dropdowns.</summary>
[Authorize(Roles = "SystemAdmin")]
public partial class AcademicController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly SemesterService _semesters;

    public AcademicController(GcaimpContext db, ProcedureRunner proc, SemesterService semesters)
    {
        _db = db;
        _proc = proc;
        _semesters = semesters;
    }

    [GeneratedRegex("^[A-Z]{2,10}[0-9]{3,4}$")]
    private static partial Regex CourseCodePattern();

    /// <summary>A procedure message without its "Error: " prefix and final full stop, ready to put in a sentence.</summary>
    private static string Reason(string? message)
    {
        string m = (message ?? "the database did not confirm the change").Trim();
        if (m.StartsWith("Error:", StringComparison.OrdinalIgnoreCase)) m = m[6..].Trim();
        return m.TrimEnd('.');
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    // =====================================================================
    // Academic Structure (a): add a program to a faculty
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Programs(int? facultyId)
    {
        var faculties = await _db.Faculties.OrderBy(f => f.FacultyName).ToListAsync();
        ViewBag.Faculties = new SelectList(faculties, nameof(Faculty.FacultyId), nameof(Faculty.FacultyName), facultyId);
        ViewBag.FacultyId = facultyId;

        var programs = await _db.Programs.Include(p => p.Faculty)
            .Where(p => facultyId == null || p.FacultyId == facultyId)
            .OrderBy(p => p.Faculty.FacultyName).ThenBy(p => p.ProgramName)
            .ToListAsync();
        return View(programs);
    }

    [HttpGet]
    public async Task<IActionResult> AddProgram(int? facultyId)
    {
        await LoadFacultiesAsync();
        return View(new AddProgramVm { FacultyId = facultyId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProgram(AddProgramVm vm)
    {
        // The name is judged after trimming, so spaces around a 150-character name do not count against the limit.
        string name = vm.Name?.Trim() ?? "";
        ModelState.Remove(nameof(vm.Name));
        if (vm.Name != null && name.Length == 0)
            ModelState.AddModelError(nameof(vm.Name), "Enter the program name (spaces alone are not a name).");
        else if (name.Length > 150)
            ModelState.AddModelError(nameof(vm.Name), "Program name can be at most 150 characters.");

        // The degree level must be exactly one of the listed values (a tampered "Bachelor " is refused, not trimmed).
        string? level = string.IsNullOrWhiteSpace(vm.DegreeLevel) ? null : vm.DegreeLevel;
        if (level != null && !AddProgramVm.DegreeLevels.Contains(level))
            ModelState.AddModelError(nameof(vm.DegreeLevel), "Choose Bachelor, Master, PhD or Diploma, or leave the degree level empty.");

        Faculty? faculty = vm.FacultyId is int fid ? await _db.Faculties.FindAsync(fid) : null;
        if (vm.FacultyId != null && faculty is null)
            ModelState.AddModelError(nameof(vm.FacultyId), "That faculty does not exist. Choose a faculty from the list.");

        if (ModelState.IsValid && faculty != null &&
            await _db.Programs.AnyAsync(p => p.FacultyId == faculty.FacultyId && p.ProgramName == name))
            ModelState.AddModelError(nameof(vm.Name), $"{faculty.FacultyName} already has a program called \"{name}\". Choose a different name.");

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AddProgram", new
            {
                Name = name,
                DegreeLevel = level,
                TotalCreditHours = vm.TotalCreditHours,
                StandardDuration = Clean(vm.StandardDuration),
                Description = Clean(vm.Description),
                FacultyID = vm.FacultyId,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Program \"{name}\" was added to {faculty!.FacultyName} successfully (ID {result.Get<int>("NewProgramID")}).";
                return RedirectToAction(nameof(Programs), new { facultyId = vm.FacultyId });
            }
            ViewData["Error"] = $"Program not added: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "Program not added. Correct the fields marked below and try again.";

        await LoadFacultiesAsync();
        return View(vm);
    }

    // =====================================================================
    // Academic Structure (b): add a core or elective course
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Courses(string? type)
    {
        if (type != null && !AddCourseVm.Types.Contains(type)) type = null;
        ViewBag.Type = type;
        var courses = await _db.Courses.Include(c => c.CoreCourse).Include(c => c.ElectiveCourse)
            .Where(c => type == null
                || (type == "Core" && c.CoreCourse != null)
                || (type == "Elective" && c.ElectiveCourse != null))
            .OrderBy(c => c.CourseCode).ToListAsync();
        return View(courses);
    }

    [HttpGet]
    public async Task<IActionResult> AddCourse()
    {
        await LoadCourseListsAsync();
        return View(new AddCourseVm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCourse(AddCourseVm vm)
    {
        string code = (vm.CourseCode ?? "").Trim().ToUpperInvariant();
        string title = (vm.Title ?? "").Trim();
        if (vm.CourseCode != null && code.Length == 0)
            ModelState.AddModelError(nameof(vm.CourseCode), "Enter the course code, for example CSEN330.");
        else if (code.Length > 0 && !CourseCodePattern().IsMatch(code))
            ModelState.AddModelError(nameof(vm.CourseCode), "Course code must be 2 to 10 letters followed by 3 or 4 digits, with no spaces (for example CSEN330).");
        else if (code.Length > 0 && await _db.Courses.AnyAsync(c => c.CourseCode == code))
            ModelState.AddModelError(nameof(vm.CourseCode), $"Course {code} already exists. Use a different code.");

        if (vm.Title != null && title.Length == 0)
            ModelState.AddModelError(nameof(vm.Title), "Enter the course title (spaces alone are not a title).");

        // The type must be exactly Core or Elective (a tampered "Core " is refused, not trimmed).
        string? type = string.IsNullOrWhiteSpace(vm.CourseType) ? null : vm.CourseType;
        if (type != null && !AddCourseVm.Types.Contains(type))
            ModelState.AddModelError(nameof(vm.CourseType), "Choose Core or Elective.");

        string? program = Clean(vm.RequiredForProgram);
        string? pool = Clean(vm.ElectivePool);
        if (type == "Core")
        {
            if (program is null)
                ModelState.AddModelError(nameof(vm.RequiredForProgram), "Choose the program this core course is required for.");
            else if (!await _db.Programs.AnyAsync(p => p.ProgramName == program))
                ModelState.AddModelError(nameof(vm.RequiredForProgram), "That program does not exist. Choose one from the list.");
        }
        else
        {
            // Core-only fields are ignored for an elective, so a hidden stale value cannot block saving.
            ModelState.Remove(nameof(vm.DefaultStudySemester));
            ModelState.Remove(nameof(vm.RequiredForProgram));
        }
        if (type == "Elective")
        {
            if (pool is null)
                ModelState.AddModelError(nameof(vm.ElectivePool), "Enter or choose the elective pool this course belongs to.");
        }
        else
        {
            ModelState.Remove(nameof(vm.ElectivePool));
            ModelState.Remove(nameof(vm.MinSelectionRule));
        }

        if (ModelState.IsValid)
        {
            bool core = type == "Core";
            var result = await _proc.ExecAsync("AddCourse", new
            {
                CourseCode = code,
                Title = title,
                Description = Clean(vm.Description),
                CreditHours = vm.CreditHours,
                Level = Clean(vm.Level),
                CourseType = type,
                DefaultStudySemester = core ? vm.DefaultStudySemester : null,
                RequiredForProgram = core ? program : null,
                ElectivePool = core ? null : pool,
                MinSelectionRule = core ? null : Clean(vm.MinSelectionRule),
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{type} course {code} \"{title}\" was added successfully.";
                return RedirectToAction(nameof(Courses), new { type });
            }
            ViewData["Error"] = $"Course not added: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "Course not added. Correct the fields marked below and try again.";

        vm.CourseCode = code.Length > 0 ? code : vm.CourseCode ?? "";
        await LoadCourseListsAsync();
        return View(vm);
    }

    // =====================================================================
    // Course Offerings (a): create an offering and assign its instructor
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Offerings(int? semesterId)
    {
        var all = await _semesters.AllAsync();
        if (all.Count == 0)
        {
            ViewBag.Semesters = new List<SemesterOption>();
            return View(new List<OfferingRow>());
        }

        Semester? semester = semesterId is int sid ? all.FirstOrDefault(s => s.SemesterId == sid) : null;
        if (semesterId != null && semester is null)
            TempData["Error"] = $"Semester {semesterId} was not found, so the current semester is shown. Choose a semester from the list.";
        semester ??= SemesterService.Current(all)!;

        ViewBag.Semesters = SemesterService.Options(all, onlyOpen: false);
        ViewBag.Semester = semester;
        ViewBag.SemesterEnded = SemesterService.HasEnded(semester);
        return View(await LoadOfferingsAsync(semester.SemesterId));
    }

    [HttpGet]
    public async Task<IActionResult> CreateOffering(int? semesterId, string? courseCode)
    {
        var vm = new CreateOfferingVm { SemesterId = semesterId, CourseCode = courseCode };
        await LoadOfferingFormAsync();
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOffering(CreateOfferingVm vm)
    {
        string section = (vm.SectionId ?? "").Trim();
        if (vm.SectionId != null && section.Length == 0)
            ModelState.AddModelError(nameof(vm.SectionId), "Enter the section, for example S1 (spaces alone are not a section).");

        string? code = Clean(vm.CourseCode)?.ToUpperInvariant();
        Course? course = code is null ? null : await _db.Courses.FindAsync(code);
        if (code != null && course is null)
            ModelState.AddModelError(nameof(vm.CourseCode), "That course does not exist. Choose a course from the list.");

        Semester? semester = vm.SemesterId is int sid ? await _db.Semesters.FindAsync(sid) : null;
        if (vm.SemesterId != null && semester is null)
            ModelState.AddModelError(nameof(vm.SemesterId), "That semester does not exist. Choose a semester from the list.");
        else if (semester != null && SemesterService.HasEnded(semester))
            ModelState.AddModelError(nameof(vm.SemesterId), $"{SemesterService.Label(semester)} has already ended. Choose the current or a future semester.");

        if (vm.DeliveryMode != null && !CreateOfferingVm.DeliveryModes.Contains(vm.DeliveryMode))
            ModelState.AddModelError(nameof(vm.DeliveryMode), "Choose In-person, Online or Hybrid.");

        if (vm.InstructorId is int iid)
        {
            var instructor = await (from i in _db.AcademicInstructors
                                    join m in _db.AcademicMembers on i.MemberId equals m.MemberId
                                    where i.MemberId == iid
                                    select new { m.FullName, m.AccountStatus }).FirstOrDefaultAsync();
            if (instructor is null)
                ModelState.AddModelError(nameof(vm.InstructorId), "That member is not an Academic Instructor. Choose an instructor from the list.");
            else if (instructor.AccountStatus != "Active")
                ModelState.AddModelError(nameof(vm.InstructorId), $"{instructor.FullName}'s account is {instructor.AccountStatus}. Choose an active instructor, or activate the account first.");
        }

        if (ModelState.IsValid && await _db.CourseOfferings.AnyAsync(o => o.CourseCode == code && o.SemesterId == vm.SemesterId && o.SectionId == section))
            ModelState.AddModelError(nameof(vm.SectionId), $"{code} already has section {section} in {SemesterService.Label(semester!)}. Use another section name.");

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("CreateCourseOffering", new
            {
                CourseCode = code,
                SemesterID = vm.SemesterId,
                SectionID = section,
                DeliveryMode = vm.DeliveryMode,
                EnrolledCount = vm.EnrolledCount ?? 0,   // a blank count is saved as 0 (D15)
                InstructorID = vm.InstructorId,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"Offering {code} section {section} was created in {SemesterService.Label(semester!)} successfully. You can now assign its teaching assistants.";
                return RedirectToAction(nameof(Offerings), new { semesterId = vm.SemesterId });
            }
            ViewData["Error"] = $"Offering not created: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "Offering not created. Correct the fields marked below and try again.";

        vm.SectionId = section.Length > 0 ? section : vm.SectionId ?? "";
        await LoadOfferingFormAsync();
        return View(vm);
    }

    // =====================================================================
    // Course Offerings (b): assign a teaching assistant to an offering
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> AssignTa(string? courseCode, int? semesterId, string? sectionId)
    {
        var offering = await FindOfferingAsync(courseCode, semesterId, sectionId);
        if (offering is null) return OfferingNotFound(semesterId);
        await LoadAssignTaAsync(offering);
        return View(new AssignOfferingTaVm { CourseCode = offering.CourseCode, SemesterId = offering.SemesterId, SectionId = offering.SectionId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTa(AssignOfferingTaVm vm)
    {
        var offering = await FindOfferingAsync(vm.CourseCode, vm.SemesterId, vm.SectionId);
        if (offering is null) return OfferingNotFound(vm.SemesterId);
        var semester = (await _db.Semesters.FindAsync(offering.SemesterId))!;

        if (SemesterService.HasEnded(semester))
        {
            TempData["Error"] = $"Teaching assistant not assigned: {SemesterService.Label(semester)} has already ended, so its offerings cannot get new teaching assistants. Choose an offering of the current or a future semester.";
            return RedirectToAction(nameof(Offerings), new { semesterId = offering.SemesterId });
        }

        string? taName = null;
        if (vm.TaId is int taId)
        {
            var ta = await (from t in _db.TeachingAssistants
                            join m in _db.AcademicMembers on t.MemberId equals m.MemberId
                            where t.MemberId == taId
                            select new { m.FullName, m.AccountStatus }).FirstOrDefaultAsync();
            if (ta is null)
                ModelState.AddModelError(nameof(vm.TaId), "That member is not a Teaching Assistant. Choose a teaching assistant from the list.");
            else if (ta.AccountStatus != "Active")
                ModelState.AddModelError(nameof(vm.TaId), $"{ta.FullName}'s account is {ta.AccountStatus}. Choose an active teaching assistant, or activate the account first.");
            else if (offering.TaNames.Count > 0 && await _db.CourseOfferings.AnyAsync(o =>
                         o.CourseCode == offering.CourseCode && o.SemesterId == offering.SemesterId && o.SectionId == offering.SectionId
                         && o.Ta.Any(t => t.MemberId == taId)))
                ModelState.AddModelError(nameof(vm.TaId), $"{ta.FullName} is already assigned to this offering. Choose another teaching assistant.");
            taName = ta?.FullName;
        }

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AssignTAToOffering", new
            {
                CourseCode = offering.CourseCode,
                SemesterID = offering.SemesterId,
                SectionID = offering.SectionId,
                TAID = vm.TaId,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{taName} was assigned to {offering.CourseCode} section {offering.SectionId} ({SemesterService.Label(semester)}) successfully.";
                return RedirectToAction(nameof(Offerings), new { semesterId = offering.SemesterId });
            }
            ViewData["Error"] = $"Teaching assistant not assigned: {Reason(result.Message)}. Choose another teaching assistant and try again.";
        }
        else ViewData["Error"] = "Teaching assistant not assigned. Correct the field marked below and try again.";

        await LoadAssignTaAsync(offering);
        return View(vm);
    }

    // =====================================================================
    // helpers
    // =====================================================================

    private IActionResult OfferingNotFound(int? semesterId)
    {
        TempData["Error"] = "That course offering was not found. Choose an offering from the list below.";
        return RedirectToAction(nameof(Offerings), new { semesterId });
    }

    private async Task<OfferingRow?> FindOfferingAsync(string? courseCode, int? semesterId, string? sectionId)
    {
        if (string.IsNullOrWhiteSpace(courseCode) || semesterId is null || string.IsNullOrWhiteSpace(sectionId)) return null;
        string code = courseCode.Trim(), section = sectionId.Trim();
        var rows = await Project(_db.CourseOfferings
            .Where(o => o.CourseCode == code && o.SemesterId == semesterId && o.SectionId == section)).ToListAsync();
        return rows.Select(ToRow).FirstOrDefault();
    }

    private async Task<List<OfferingRow>> LoadOfferingsAsync(int semesterId) =>
        (await Project(_db.CourseOfferings.Where(o => o.SemesterId == semesterId)
            .OrderBy(o => o.CourseCode).ThenBy(o => o.SectionId)).ToListAsync())
        .Select(ToRow).ToList();

    /// <summary>Filter and order the offerings first, then project (EF cannot filter on the projected record).</summary>
    private static IQueryable<OfferingData> Project(IQueryable<CourseOffering> offerings) =>
        offerings.Select(o => new OfferingData(
            o.CourseCode, o.CourseCodeNavigation.Title, o.SemesterId, o.SectionId, o.DeliveryMode, o.EnrolledCount,
            o.OfferingStatus, o.InstructorId, o.Instructor.Member.FullName,
            o.Ta.OrderBy(t => t.Member.FullName).Select(t => t.Member.FullName).ToList()));

    private sealed record OfferingData(string CourseCode, string Title, int SemesterId, string SectionId, string? DeliveryMode,
        int EnrolledCount, string OfferingStatus, int InstructorId, string InstructorName, List<string> Tas);

    private static OfferingRow ToRow(OfferingData d) => new(d.CourseCode, d.Title, d.SemesterId, d.SectionId, d.DeliveryMode,
        d.EnrolledCount, d.OfferingStatus, d.InstructorId, d.InstructorName, d.Tas);

    private async Task LoadFacultiesAsync()
    {
        var faculties = await _db.Faculties.OrderBy(f => f.FacultyName).ToListAsync();
        ViewBag.Faculties = new SelectList(faculties, nameof(Faculty.FacultyId), nameof(Faculty.FacultyName));
    }

    private async Task LoadCourseListsAsync()
    {
        ViewBag.ProgramNames = await _db.Programs.Select(p => p.ProgramName).Distinct().OrderBy(n => n).ToListAsync();
        ViewBag.Pools = await _db.ElectiveCourses.Where(e => e.ElectivePool != null)
            .Select(e => e.ElectivePool!).Distinct().OrderBy(n => n).ToListAsync();
    }

    private async Task LoadOfferingFormAsync()
    {
        var courses = await _db.Courses.OrderBy(c => c.CourseCode)
            .Select(c => new { c.CourseCode, Label = c.CourseCode + " · " + c.Title }).ToListAsync();
        ViewBag.Courses = new SelectList(courses, "CourseCode", "Label");
        ViewBag.Semesters = SemesterService.Options(await _semesters.AllAsync(), onlyOpen: true);
        var instructors = await (from i in _db.AcademicInstructors
                                 join m in _db.AcademicMembers on i.MemberId equals m.MemberId
                                 where m.AccountStatus == "Active"
                                 orderby m.FullName
                                 select new { i.MemberId, Label = m.FullName + " (ID " + i.MemberId + ")" }).ToListAsync();
        ViewBag.Instructors = new SelectList(instructors, "MemberId", "Label");
    }

    private async Task LoadAssignTaAsync(OfferingRow offering)
    {
        var semester = (await _db.Semesters.FindAsync(offering.SemesterId))!;
        ViewBag.Offering = offering;
        ViewBag.SemesterLabel = SemesterService.Label(semester);
        ViewBag.SemesterEnded = SemesterService.HasEnded(semester);

        var assigned = await _db.CourseOfferings
            .Where(o => o.CourseCode == offering.CourseCode && o.SemesterId == offering.SemesterId && o.SectionId == offering.SectionId)
            .SelectMany(o => o.Ta.Select(t => t.MemberId)).ToListAsync();
        var tas = await (from t in _db.TeachingAssistants
                         join m in _db.AcademicMembers on t.MemberId equals m.MemberId
                         join s in _db.AcademicMembers on t.SupervisorId equals s.MemberId
                         where m.AccountStatus == "Active" && !assigned.Contains(t.MemberId)
                         orderby m.FullName
                         select new { t.MemberId, Label = m.FullName + " (ID " + t.MemberId + ") · supervisor " + s.FullName }).ToListAsync();
        ViewBag.Tas = new SelectList(tas, "MemberId", "Label");
    }
}
