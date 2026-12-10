using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using GCAIMP_UI.Models;
using GCAIMP_UI.Services;
using GCAIMP_UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Controllers;

/// <summary>Component 2 (Instructor): intended learning outcomes, their mapping to PLOs, and outcome assessments.
/// Writes go through the Milestone 2 procedures AddILO, UpdateILO, MapILOToPLO, RecordOutcomeAssessment and
/// AddCorrectiveAction; ownership is checked here first (C2-2), so a refused request changes nothing.</summary>
[Authorize(Roles = "Instructor")]
public partial class OutcomesController : Controller
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;
    private readonly OutcomeQueries _q;

    public OutcomesController(GcaimpContext db, ProcedureRunner proc, OutcomeQueries q)
    {
        _db = db;
        _proc = proc;
        _q = q;
    }

    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>A procedure message without its "Error: " prefix and final full stop, ready to put in a sentence.</summary>
    private static string Reason(string? message)
    {
        string m = (message ?? "the database did not confirm the change").Trim();
        if (m.StartsWith("Error:", StringComparison.OrdinalIgnoreCase)) m = m[6..].Trim();
        return m.TrimEnd('.');
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private IActionResult BackToCourses(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Courses));
    }

    // =====================================================================
    // Learning Outcomes (a): the instructor's courses and their ILOs
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> Courses()
    {
        var codes = await _q.MyCourseCodesAsync(Me);
        var today = SemesterService.Today;
        var courses = await _db.Courses.Include(c => c.CoreCourse).Include(c => c.ElectiveCourse)
            .Where(c => codes.Contains(c.CourseCode)).ToListAsync();
        var iloCounts = await _db.Ilos.Where(i => codes.Contains(i.CourseCode))
            .GroupBy(i => i.CourseCode).Select(g => new { g.Key, N = g.Count() }).ToListAsync();
        var mapCounts = await _db.OutcomeMappings.Where(m => codes.Contains(m.CourseCode))
            .GroupBy(m => m.CourseCode).Select(g => new { g.Key, N = g.Count() }).ToListAsync();
        var terms = await _db.CourseOfferings
            .Where(o => codes.Contains(o.CourseCode) && o.InstructorId == Me && o.Semester.EndDate >= today)
            .Select(o => new { o.CourseCode, o.Semester.SemesterName, o.Semester.AcademicYear, o.Semester.StartDate, o.SectionId })
            .ToListAsync();

        var rows = courses.OrderBy(c => c.CourseCode).Select(c => new MyCourseRow(
            c.CourseCode, c.Title, TypeLabel(c),
            iloCounts.FirstOrDefault(x => x.Key == c.CourseCode)?.N ?? 0,
            mapCounts.FirstOrDefault(x => x.Key == c.CourseCode)?.N ?? 0,
            terms.Where(t => t.CourseCode == c.CourseCode).OrderBy(t => t.StartDate).ThenBy(t => t.SectionId)
                 .Select(t => $"{t.SemesterName} {t.AcademicYear} · {t.SectionId}").ToList())).ToList();
        return View(rows);
    }

    private static string TypeLabel(Course c) =>
        c.CoreCourse != null ? $"Core · {c.CoreCourse.RequiredForProgram}"
        : c.ElectiveCourse != null ? $"Elective · {c.ElectiveCourse.ElectivePool}" : "Course";

    [HttpGet]
    public async Task<IActionResult> Ilos(string? courseCode)
    {
        var course = await _q.MyCourseAsync(Me, courseCode);
        if (course is null) return BackToCourses(await _q.NotMyCourseReasonAsync(Me, courseCode));

        var ilos = await _proc.SelectAsync("ViewCourseILOs", new { CourseCode = course.CourseCode });
        if (ilos.Message != null && ilos.Rows.Count == 0)
            ViewData["Error"] = $"The ILOs could not be loaded: {ilos.Message}.";
        ViewBag.Course = course;
        ViewBag.TypeLabel = TypeLabel(course);
        ViewBag.Mappings = await MappingsOfAsync(new[] { course.CourseCode });
        return View(ilos.Rows.OrderBy(r => OutcomeQueries.PloSortKey(r["ILOCode"]?.ToString() ?? "")).ToList());
    }

    // ---------- add an ILO ----------

    [HttpGet]
    public async Task<IActionResult> AddIlo(string? courseCode)
    {
        var course = await _q.MyCourseAsync(Me, courseCode);
        if (course is null) return BackToCourses(await _q.NotMyCourseReasonAsync(Me, courseCode));
        ViewBag.Course = course;
        return View(new IloVm { CourseCode = course.CourseCode, IloCode = await _q.NextIloCodeAsync(course.CourseCode) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddIlo(IloVm vm)
    {
        var course = await _q.MyCourseAsync(Me, vm.CourseCode);
        if (course is null) return BackToCourses("ILO not added. " + await _q.NotMyCourseReasonAsync(Me, vm.CourseCode));
        vm.CourseCode = course.CourseCode;

        string code = (vm.IloCode ?? "").Trim();
        string statement = (vm.Statement ?? "").Trim();
        CheckLevel(vm.CognitiveLevel);
        if (code.Length > 0 && ModelState.GetFieldValidationState(nameof(vm.IloCode)) != Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid)
        {
            var existing = await _db.Ilos.Where(i => i.CourseCode == course.CourseCode).Select(i => i.Ilocode).ToListAsync();
            if (existing.Any(e => string.Equals(e.Trim(), code, StringComparison.OrdinalIgnoreCase)))
                ModelState.AddModelError(nameof(vm.IloCode),
                    $"{course.CourseCode} already has an ILO with the code {code}. Use the next free code ({await _q.NextIloCodeAsync(course.CourseCode)}) or another unused code.");
        }

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("AddILO", new
            {
                CourseCode = course.CourseCode,
                ILOCode = code,
                Statement = statement,
                CognitiveLevel = vm.CognitiveLevel,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{code} was added to {course.CourseCode} successfully. You can now map it to a program learning outcome.";
                return RedirectToAction(nameof(Ilos), new { courseCode = course.CourseCode });
            }
            ViewData["Error"] = $"ILO not added: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "ILO not added. Correct the fields marked below and try again.";

        ViewBag.Course = course;
        return View(vm);
    }

    private void CheckLevel(string? level)
    {
        if (level != null && !OutcomeQueries.CognitiveLevels.Contains(level))
            ModelState.AddModelError(nameof(IloVm.CognitiveLevel), "Choose one of the listed levels: Remember, Understand, Apply, Analyze, Evaluate or Create.");
    }

    // ---------- edit an ILO (C2-13) ----------

    [HttpGet]
    public async Task<IActionResult> EditIlo(string? courseCode, string? iloCode)
    {
        var course = await _q.MyCourseAsync(Me, courseCode);
        if (course is null) return BackToCourses(await _q.NotMyCourseReasonAsync(Me, courseCode));
        var ilo = await FindIloAsync(course.CourseCode, iloCode);
        if (ilo is null) return IloNotFound(course.CourseCode, iloCode);
        ViewBag.Course = course;
        return View(new IloVm { CourseCode = course.CourseCode, IloCode = ilo.Ilocode, Statement = ilo.Ilostatement, CognitiveLevel = ilo.CognitiveLevel });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditIlo(IloVm vm)
    {
        var course = await _q.MyCourseAsync(Me, vm.CourseCode);
        if (course is null) return BackToCourses("ILO not changed. " + await _q.NotMyCourseReasonAsync(Me, vm.CourseCode));
        var ilo = await FindIloAsync(course.CourseCode, vm.IloCode);
        if (ilo is null) return IloNotFound(course.CourseCode, vm.IloCode);
        vm.CourseCode = course.CourseCode;
        vm.IloCode = ilo.Ilocode;
        ModelState.Remove(nameof(vm.IloCode));   // the code is shown, not edited

        string statement = (vm.Statement ?? "").Trim();
        CheckLevel(vm.CognitiveLevel);

        if (ModelState.IsValid)
        {
            if (statement == ilo.Ilostatement && vm.CognitiveLevel == ilo.CognitiveLevel)
            {
                TempData["Success"] = $"Nothing to save: {ilo.Ilocode} of {course.CourseCode} already has this statement and level.";
                return RedirectToAction(nameof(Ilos), new { courseCode = course.CourseCode });
            }
            var result = await _proc.ExecAsync("UpdateILO", new
            {
                CourseCode = course.CourseCode,
                ILOCode = ilo.Ilocode,
                Statement = statement,
                CognitiveLevel = vm.CognitiveLevel,
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{ilo.Ilocode} of {course.CourseCode} was updated successfully.";
                return RedirectToAction(nameof(Ilos), new { courseCode = course.CourseCode });
            }
            ViewData["Error"] = $"ILO not changed: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "ILO not changed. Correct the fields marked below and try again.";

        ViewBag.Course = course;
        return View(vm);
    }

    private async Task<Ilo?> FindIloAsync(string courseCode, string? iloCode)
    {
        if (string.IsNullOrWhiteSpace(iloCode)) return null;
        string code = iloCode.Trim();
        return await _db.Ilos.FirstOrDefaultAsync(i => i.CourseCode == courseCode && i.Ilocode == code);
    }

    private IActionResult IloNotFound(string courseCode, string? iloCode)
    {
        TempData["Error"] = string.IsNullOrWhiteSpace(iloCode)
            ? $"No ILO was chosen. Choose an ILO from the list of {courseCode}."
            : $"{courseCode} has no ILO with the code \"{iloCode.Trim()}\". Choose an ILO from the list below.";
        return RedirectToAction(nameof(Ilos), new { courseCode });
    }

    // =====================================================================
    // Learning Outcomes (b): map an ILO to a program learning outcome
    // =====================================================================

    [HttpGet]
    public async Task<IActionResult> MapIlo(string? courseCode, string? iloCode)
    {
        var course = await _q.MyCourseAsync(Me, courseCode);
        if (course is null) return BackToCourses(await _q.NotMyCourseReasonAsync(Me, courseCode));
        var ilo = await FindIloAsync(course.CourseCode, iloCode);
        if (ilo is null) return IloNotFound(course.CourseCode, iloCode);
        await LoadMapFormAsync(course, ilo);
        return View(new MapIloVm { CourseCode = course.CourseCode, IloCode = ilo.Ilocode });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MapIlo(MapIloVm vm)
    {
        var course = await _q.MyCourseAsync(Me, vm.CourseCode);
        if (course is null) return BackToCourses("Mapping not created. " + await _q.NotMyCourseReasonAsync(Me, vm.CourseCode));
        var ilo = await FindIloAsync(course.CourseCode, vm.IloCode);
        if (ilo is null) return IloNotFound(course.CourseCode, vm.IloCode);
        vm.CourseCode = course.CourseCode;
        vm.IloCode = ilo.Ilocode;

        var options = await _q.PloOptionsAsync(Me, course);
        PloOption? plo = vm.Plo is null ? null : options.FirstOrDefault(o => o.Value == vm.Plo);
        if (vm.Plo != null && plo is null)
        {
            string rule = course.CoreCourse != null
                ? $"{course.CourseCode} is a core course of {course.CoreCourse.RequiredForProgram}, so it can only be mapped to that program's PLOs"
                : $"{course.CourseCode} is an elective, so it can only be mapped to PLOs of your faculty's programs";
            ModelState.AddModelError(nameof(vm.Plo), $"That PLO cannot be used: {rule}. Choose a PLO from the list.");
        }
        if (vm.CoverageLevel != null && !OutcomeQueries.CoverageLevels.Contains(vm.CoverageLevel))
            ModelState.AddModelError(nameof(vm.CoverageLevel), "Choose Introduced, Reinforced or Mastered.");
        if (vm.AssessmentPoint != null && vm.AssessmentPoint != "Yes" && vm.AssessmentPoint != "No")
            ModelState.AddModelError(nameof(vm.AssessmentPoint), "Choose Yes or No for the assessment point.");

        if (plo != null)
        {
            var existing = await _db.OutcomeMappings.FirstOrDefaultAsync(m => m.CourseCode == course.CourseCode
                && m.Ilocode == ilo.Ilocode && m.ProgramId == plo.ProgramId && m.Plocode == plo.PloCode);
            if (existing != null)
                ModelState.AddModelError(nameof(vm.Plo), existing.MappingStatus switch
                {
                    "Rejected" => $"Mapping #{existing.MappingId} of {ilo.Ilocode} to {plo.PloCode} was rejected by a curriculum reviewer, so it cannot be submitted again. Choose a different PLO.",
                    "Approved" => $"{ilo.Ilocode} is already mapped to {plo.PloCode} of {plo.ProgramName} and the mapping is approved (#{existing.MappingId}). Choose a different PLO.",
                    _ => $"{ilo.Ilocode} is already mapped to {plo.PloCode} of {plo.ProgramName} and that mapping is waiting for review (#{existing.MappingId}). Choose a different PLO.",
                });
        }

        if (ModelState.IsValid)
        {
            var result = await _proc.ExecAsync("MapILOToPLO", new
            {
                CourseCode = course.CourseCode,
                ILOCode = ilo.Ilocode,
                ProgramID = plo!.ProgramId,
                PLOCode = plo.PloCode,
                CoverageLevel = vm.CoverageLevel,
                IsAssessmentPoint = vm.AssessmentPoint == "Yes",
            });
            if (result.Succeeded)
            {
                TempData["Success"] = $"{course.CourseCode} {ilo.Ilocode} was mapped to {plo.PloCode} of {plo.ProgramName} successfully (mapping #{result.Get<int>("NewMappingID")}). It is now Pending until a curriculum reviewer approves or rejects it.";
                return RedirectToAction(nameof(Ilos), new { courseCode = course.CourseCode });
            }
            ViewData["Error"] = $"Mapping not created: {Reason(result.Message)}. Correct the details below and try again.";
        }
        else ViewData["Error"] = "Mapping not created. Correct the fields marked below and try again.";

        await LoadMapFormAsync(course, ilo);
        return View(vm);
    }

    private async Task LoadMapFormAsync(Course course, Ilo ilo)
    {
        ViewBag.Course = course;
        ViewBag.Ilo = ilo;
        ViewBag.PloOptions = await _q.PloOptionsAsync(Me, course);
        ViewBag.Rule = course.CoreCourse != null
            ? $"{course.CourseCode} is a core course of {course.CoreCourse.RequiredForProgram}, so only that program's PLOs are listed."
            : $"{course.CourseCode} is an elective, so the PLOs of every program in your faculty are listed.";
        ViewBag.Existing = (await MappingsOfAsync(new[] { course.CourseCode })).Where(m => m.IloCode == ilo.Ilocode).ToList();
    }

    // ---------- the instructor's mappings ----------

    [HttpGet]
    public async Task<IActionResult> Mappings()
    {
        var codes = await _q.MyCourseCodesAsync(Me);
        return View(await MappingsOfAsync(codes));
    }

    private async Task<List<MappingRow>> MappingsOfAsync(IEnumerable<string> courseCodes)
    {
        var codes = courseCodes.ToList();
        var rows = await _db.OutcomeMappings.Where(m => codes.Contains(m.CourseCode))
            .Select(m => new MappingRow(m.MappingId, m.CourseCode, m.Ilocode, m.Plo.Program.ProgramName, m.Plocode,
                m.CoverageLevel, m.IsAssessmentPoint, m.MappingStatus))
            .ToListAsync();
        return rows.OrderBy(r => r.CourseCode).ThenBy(r => OutcomeQueries.PloSortKey(r.IloCode)).ThenBy(r => r.MappingId).ToList();
    }
}
