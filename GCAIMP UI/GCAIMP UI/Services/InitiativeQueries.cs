using GCAIMP_UI.Models;
using GCAIMP_UI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Services;

/// <summary>Component 4 lookups (plain table reads plus the Milestone 2 read functions; writes go through procedures).
/// C4-2: an instructor registers initiatives for offerings they teach in the current or a future semester.
/// C4-6: an initiative's page shows progress (ViewInitiativeProgress, CalculateInitiativeCompletion),
/// evidence (ViewInitiativeEvidence) and its approval history.</summary>
public class InitiativeQueries
{
    private readonly GcaimpContext _db;
    private readonly ProcedureRunner _proc;

    public InitiativeQueries(GcaimpContext db, ProcedureRunner proc)
    {
        _db = db;
        _proc = proc;
    }

    public static string OfferingKey(string course, int semester, string section) => $"{course}|{semester}|{section}";

    public static (string Course, int Semester, string Section)? SplitKey(string? key)
    {
        var parts = key?.Split('|');
        if (parts is not { Length: 3 } || !int.TryParse(parts[1], out int sem)) return null;
        return (parts[0], sem, parts[2]);
    }

    public Task<int> FacultyOfAsync(int memberId) =>
        _db.AcademicMembers.Where(m => m.MemberId == memberId).Select(m => m.FacultyId).FirstOrDefaultAsync();

    /// <summary>The faculty this member is dean of, or null.</summary>
    public Task<Faculty?> DeanFacultyAsync(int deanId) =>
        _db.Faculties.FirstOrDefaultAsync(f => f.DeanId == deanId);

    /// <summary>C4-2: the offerings an instructor teaches in the current or a future semester.</summary>
    public async Task<List<(string Key, string Label)>> MyOpenOfferingsAsync(int instructorId)
    {
        var today = SemesterService.Today;
        var rows = await _db.CourseOfferings
            .Where(o => o.InstructorId == instructorId && o.Semester.EndDate >= today)
            .OrderBy(o => o.Semester.StartDate).ThenBy(o => o.CourseCode).ThenBy(o => o.SectionId)
            .Select(o => new { o.CourseCode, o.SemesterId, o.SectionId, o.CourseCodeNavigation.Title, o.Semester.SemesterName, o.Semester.AcademicYear })
            .ToListAsync();
        return rows.Select(o => (OfferingKey(o.CourseCode, o.SemesterId, o.SectionId),
            $"{o.CourseCode} {o.SectionId} · {o.SemesterName} {o.AcademicYear} — {o.Title}")).ToList();
    }

    /// <summary>The instructor's missed-target assessments of a course (any of their offerings of it).</summary>
    public async Task<List<(int Id, string Label)>> MyUnmetAssessmentsAsync(int instructorId, string courseCode)
    {
        var rows = await (
            from a in _db.OutcomeAssessments
            join o in _db.CourseOfferings on new { a.CourseCode, a.SemesterId, a.SectionId }
                equals new { o.CourseCode, o.SemesterId, o.SectionId }
            where o.InstructorId == instructorId && a.TargetMet == false && a.CourseCode == courseCode
            orderby a.AssessmentId
            select new { a.AssessmentId, a.Ilocode, a.Instrument, a.AttainedValue, a.TargetThreshold }).ToListAsync();
        return rows.Select(a => (a.AssessmentId, $"#{a.AssessmentId} {a.Ilocode} · {a.Instrument} (attained {a.AttainedValue} of target {a.TargetThreshold})")).ToList();
    }

    /// <summary>Semesters that have not ended (for the target start semester).</summary>
    public async Task<List<(int Id, string Label)>> OpenSemestersAsync()
    {
        var today = SemesterService.Today;
        var list = await _db.Semesters.Where(s => s.EndDate >= today).OrderBy(s => s.StartDate).ToListAsync();
        return list.Select(s => (s.SemesterId, SemesterService.Label(s) + (s.StartDate <= today ? " (current)" : " (upcoming)"))).ToList();
    }

    /// <summary>I-e: initiatives I submitted or am a member of (ViewMyInitiatives).</summary>
    public async Task<List<MyInitiativeRow>> MineAsync(int memberId)
    {
        var rows = await _proc.SelectAsync("ViewMyInitiatives", new { MemberID = memberId });
        var list = new List<MyInitiativeRow>();
        foreach (var r in rows.Rows)
        {
            var id = Convert.ToInt32(r["InitiativeID"]);
            // Same function as the initiative page, so the list and the page always agree (C4-6).
            var completion = await _proc.ScalarAsync("CalculateInitiativeCompletion", new { InitiativeID = id });
            list.Add(new MyInitiativeRow(
                id,
                r["Title"]?.ToString() ?? "",
                r["MyRole"]?.ToString() ?? "",
                r["Status"]?.ToString() ?? "",
                r["Deadline"] is DateTime d ? DateOnly.FromDateTime(d) : null,
                completion.First?["Value"] is decimal c ? c : 0m));
        }
        return list.OrderByDescending(r => r.IsSubmitter).ThenByDescending(r => r.InitiativeId).ToList();
    }

    /// <summary>True when the member submitted the initiative or is assigned to it.</summary>
    public Task<bool> CanViewAsync(int initiativeId, int memberId) =>
        _db.InnovationInitiatives.AnyAsync(i => i.InitiativeId == initiativeId &&
            (i.SubmitterId == memberId || i.InitiativeMembers.Any(m => m.MemberId == memberId)));

    /// <summary>The initiative's page: details, type, progress, milestones, evidence and history.</summary>
    public async Task<InitiativePageVm?> LoadAsync(int id, int viewerId)
    {
        var vm = await _db.InnovationInitiatives.Where(i => i.InitiativeId == id)
            .Select(i => new InitiativePageVm
            {
                InitiativeId = i.InitiativeId,
                Title = i.Title,
                Description = i.InitiativeDescription,
                Motivation = i.Motivation,
                Status = i.InitiativeStatus,
                Offering = i.CourseCode + " " + i.SectionId + " · " + i.CourseOffering.Semester.SemesterName + " " + i.CourseOffering.Semester.AcademicYear,
                Faculty = i.Faculty.FacultyName,
                SubmitterId = i.SubmitterId,
                Submitter = i.Submitter.FullName,
                RegistrationDate = i.RegistrationDate,
                Deadline = i.ImplementationDeadline,
                TargetStart = i.TargetStartSemester == null ? null : i.TargetStartSemester.SemesterName + " " + i.TargetStartSemester.AcademicYear,
                AssessmentId = i.AssessmentId,
            })
            .FirstOrDefaultAsync();
        if (vm is null) return null;
        vm.IsOwner = vm.SubmitterId == viewerId;

        if (await _db.AiToolIntegrations.AnyAsync(x => x.InitiativeId == id)) vm.Types.Add(C4Lists.AiType);
        if (await _db.MethodologyChanges.AnyAsync(x => x.InitiativeId == id)) vm.Types.Add(C4Lists.MethodType);
        if (await _db.AssessmentRedesigns.AnyAsync(x => x.InitiativeId == id)) vm.Types.Add(C4Lists.RedesignType);

        var completion = await _proc.ScalarAsync("CalculateInitiativeCompletion", new { InitiativeID = id });
        vm.Completion = completion.First?["Value"] is decimal c ? c : 0;

        var progress = await _proc.SelectAsync("ViewInitiativeProgress", new { InitiativeID = id });
        vm.Milestones = progress.Rows.Select(r => new MilestoneRow(
                Convert.ToInt32(r["SeqNo"]),
                r["Title"]?.ToString() ?? "",
                DateOnly.FromDateTime((DateTime)r["DueDate"]!),
                r["CompletionDate"] is DateTime cd ? DateOnly.FromDateTime(cd) : null,
                r["MilestoneStatus"]?.ToString() ?? "",
                r["IsOverdue"] is bool b && b))
            .OrderBy(m => m.SeqNo).ToList();

        var evidence = await _proc.SelectAsync("ViewInitiativeEvidence", new { InitiativeID = id });
        vm.Evidence = evidence.Rows.Select(r => new EvidenceRow(
                Convert.ToInt32(r["EvidenceID"]),
                r["EvidenceTitle"]?.ToString() ?? "",
                r["FilePathOrURL"]?.ToString() ?? "",
                r["ArtifactType"]?.ToString(),
                r["MilestoneTitle"]?.ToString(),
                DateOnly.FromDateTime((DateTime)r["UploadDate"]!)))
            .OrderBy(e => e.EvidenceId).ToList();

        vm.History = await _db.ApprovalRecords.Where(a => a.InitiativeId == id)
            .OrderBy(a => a.ApprovalId)
            .Select(a => new HistoryRow(a.ApprovalId, a.Decision, a.DecisionLevel, a.Decider.FullName, a.DecisionDate, a.Comments))
            .ToListAsync();
        return vm;
    }
}
