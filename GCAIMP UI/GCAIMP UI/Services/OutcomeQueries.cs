using System.Text.RegularExpressions;
using GCAIMP_UI.Models;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Services;

/// <summary>Component 2 lookups and ownership rules (plain table reads; all writes go through the procedures).
/// C2-1: an instructor's courses are the ones they teach in the current or a future semester.
/// C2-4: a core course maps to the PLOs of the program it is core for; an elective to any program of the instructor's faculty.
/// C2-6/C2-17: a reviewer works on the programs of their own faculty.</summary>
public partial class OutcomeQueries
{
    private readonly GcaimpContext _db;

    public OutcomeQueries(GcaimpContext db) => _db = db;

    public static readonly string[] CognitiveLevels = { "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create" };
    public static readonly string[] CoverageLevels = { "Introduced", "Reinforced", "Mastered" };

    [GeneratedRegex("^ILO([0-9]+)$", RegexOptions.IgnoreCase)]
    private static partial Regex IloNumber();

    // ---------- instructors ----------

    /// <summary>Codes of the courses the instructor teaches in the current or a future semester (C2-1).</summary>
    public async Task<List<string>> MyCourseCodesAsync(int instructorId)
    {
        var today = SemesterService.Today;
        return await _db.CourseOfferings
            .Where(o => o.InstructorId == instructorId && o.Semester.EndDate >= today)
            .Select(o => o.CourseCode).Distinct().OrderBy(c => c).ToListAsync();
    }

    /// <summary>The course with this code if it is one of the instructor's courses (C2-1), otherwise null.
    /// The code is trimmed; the database compares it without regard to case.</summary>
    public async Task<Course?> MyCourseAsync(int instructorId, string? courseCode)
    {
        if (string.IsNullOrWhiteSpace(courseCode)) return null;
        string code = courseCode.Trim();
        var today = SemesterService.Today;
        bool mine = await _db.CourseOfferings.AnyAsync(o =>
            o.CourseCode == code && o.InstructorId == instructorId && o.Semester.EndDate >= today);
        if (!mine) return null;
        return await _db.Courses.Include(c => c.CoreCourse).Include(c => c.ElectiveCourse)
            .FirstOrDefaultAsync(c => c.CourseCode == code);
    }

    /// <summary>Why a course code is refused for ILO work, as a sentence with the fix.</summary>
    public async Task<string> NotMyCourseReasonAsync(int instructorId, string? courseCode)
    {
        if (string.IsNullOrWhiteSpace(courseCode))
            return "No course was chosen. Open My courses and choose one of your courses.";
        string code = courseCode.Trim();
        if (!await _db.Courses.AnyAsync(c => c.CourseCode == code))
            return $"Course \"{code}\" does not exist. Open My courses and choose one of your courses.";
        if (await _db.CourseOfferings.AnyAsync(o => o.CourseCode == code && o.InstructorId == instructorId))
            return $"You taught {code.ToUpperInvariant()} only in semesters that have ended. ILOs can only be added and mapped for courses you teach in the current or a future semester; ask a System Admin if an offering is missing.";
        return $"You do not teach {code.ToUpperInvariant()} in the current or a future semester, so you cannot change its learning outcomes. Choose one of your courses from My courses.";
    }

    /// <summary>The next free code ILOn of a course: one more than the highest ILOn number in use.</summary>
    public async Task<string> NextIloCodeAsync(string courseCode)
    {
        var codes = await _db.Ilos.Where(i => i.CourseCode == courseCode).Select(i => i.Ilocode).ToListAsync();
        int max = codes.Select(c => IloNumber().Match(c.Trim())).Where(m => m.Success)
            .Select(m => int.TryParse(m.Groups[1].Value, out int n) ? n : 0).DefaultIfEmpty(0).Max();
        return $"ILO{max + 1}";
    }

    /// <summary>The PLOs an ILO of this course may be mapped to (C2-4), ordered by program then code.</summary>
    public async Task<List<PloOption>> PloOptionsAsync(int instructorId, Course course)
    {
        IQueryable<Plo> plos;
        if (course.CoreCourse != null)
        {
            string? program = course.CoreCourse.RequiredForProgram;
            plos = _db.Plos.Where(p => p.Program.ProgramName == program);
        }
        else
        {
            int faculty = await _db.AcademicMembers.Where(m => m.MemberId == instructorId).Select(m => m.FacultyId).FirstAsync();
            plos = _db.Plos.Where(p => p.Program.FacultyId == faculty);
        }
        var rows = await plos.Select(p => new { p.ProgramId, p.Program.ProgramName, p.Plocode, p.Plostatement }).ToListAsync();
        return rows.OrderBy(p => p.ProgramName).ThenBy(p => PloSortKey(p.Plocode))
            .Select(p => new PloOption(p.ProgramId, p.ProgramName, p.Plocode, p.Plostatement)).ToList();
    }

    /// <summary>Sorts PLO2 before PLO10.</summary>
    public static (int, string) PloSortKey(string code)
    {
        var m = Regex.Match(code, "([0-9]+)$");
        return (m.Success && int.TryParse(m.Groups[1].Value, out int n) ? n : int.MaxValue, code);
    }

    /// <summary>The offering if the instructor teaches it (any semester, C2-9), otherwise null.</summary>
    public async Task<OfferingInfo?> MyOfferingAsync(int instructorId, string? courseCode, int? semesterId, string? sectionId)
    {
        if (string.IsNullOrWhiteSpace(courseCode) || semesterId is null || string.IsNullOrWhiteSpace(sectionId)) return null;
        string code = courseCode.Trim(), section = sectionId.Trim();
        var row = await _db.CourseOfferings
            .Where(o => o.CourseCode == code && o.SemesterId == semesterId && o.SectionId == section && o.InstructorId == instructorId)
            .Select(o => new { o.CourseCode, o.CourseCodeNavigation.Title, o.SemesterId, o.Semester.SemesterName, o.Semester.AcademicYear, o.Semester.StartDate, o.Semester.EndDate, o.SectionId })
            .FirstOrDefaultAsync();
        return row is null ? null : new OfferingInfo(row.CourseCode, row.Title, row.SemesterId,
            $"{row.SemesterName} {row.AcademicYear}", row.StartDate, row.EndDate < SemesterService.Today, row.SectionId);
    }

    /// <summary>Every offering the instructor teaches, newest semester first.</summary>
    public async Task<List<OfferingInfo>> MyOfferingsAsync(int instructorId)
    {
        var rows = await _db.CourseOfferings.Where(o => o.InstructorId == instructorId)
            .Select(o => new { o.CourseCode, o.CourseCodeNavigation.Title, o.SemesterId, o.Semester.SemesterName, o.Semester.AcademicYear, o.Semester.StartDate, o.Semester.EndDate, o.SectionId })
            .ToListAsync();
        var today = SemesterService.Today;
        return rows.OrderByDescending(r => r.StartDate).ThenBy(r => r.CourseCode).ThenBy(r => r.SectionId)
            .Select(r => new OfferingInfo(r.CourseCode, r.Title, r.SemesterId, $"{r.SemesterName} {r.AcademicYear}", r.StartDate, r.EndDate < today, r.SectionId))
            .ToList();
    }

    /// <summary>True when the assessment was recorded in one of the instructor's offerings.</summary>
    public Task<bool> OwnsAssessmentAsync(int instructorId, int assessmentId) =>
        _db.OutcomeAssessments.AnyAsync(a => a.AssessmentId == assessmentId && a.CourseOffering.InstructorId == instructorId);

    // ---------- reviewers ----------

    /// <summary>The programs of the member's faculty (C2-6, C2-17), by name.</summary>
    public async Task<List<Models.Program>> FacultyProgramsAsync(int memberId)
    {
        int faculty = await _db.AcademicMembers.Where(m => m.MemberId == memberId).Select(m => m.FacultyId).FirstAsync();
        return await _db.Programs.Where(p => p.FacultyId == faculty).OrderBy(p => p.ProgramName).ToListAsync();
    }

    /// <summary>The Pending mappings of the given programs, oldest first.</summary>
    public Task<List<PendingMappingRow>> PendingMappingsAsync(IEnumerable<int> programIds)
    {
        var ids = programIds.ToList();
        return _db.OutcomeMappings
            .Where(m => m.MappingStatus == "Pending" && ids.Contains(m.ProgramId))
            .OrderBy(m => m.MappingId)
            .Select(m => new PendingMappingRow(m.MappingId, m.CourseCode, m.Ilo.CourseCodeNavigation.Title, m.Ilocode, m.Ilo.Ilostatement,
                m.ProgramId, m.Plo.Program.ProgramName, m.Plocode, m.Plo.Plostatement, m.CoverageLevel, m.IsAssessmentPoint))
            .ToListAsync();
    }
}

public record PloOption(int ProgramId, string ProgramName, string PloCode, string Statement)
{
    /// <summary>The form value: "programId|PLOcode".</summary>
    public string Value => $"{ProgramId}|{PloCode}";
}

public record OfferingInfo(string CourseCode, string CourseTitle, int SemesterId, string SemesterLabel, DateOnly SemesterStart, bool Ended, string SectionId)
{
    public string Label => $"{CourseCode} · {SemesterLabel} · section {SectionId}";
}

public record PendingMappingRow(int MappingId, string CourseCode, string CourseTitle, string IloCode, string IloStatement,
    int ProgramId, string ProgramName, string PloCode, string PloStatement, string CoverageLevel, bool IsAssessmentPoint);
