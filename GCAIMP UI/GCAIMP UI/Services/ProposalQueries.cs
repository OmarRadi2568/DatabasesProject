using GCAIMP_UI.Models;
using GCAIMP_UI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Services;

/// <summary>Plain table reads shared by the Component 3 pages (writes always go through procedures).</summary>
public class ProposalQueries
{
    private readonly GcaimpContext _db;

    public ProposalQueries(GcaimpContext db) => _db = db;

    /// <summary>A proposal with its details, status and full history; null if it does not exist.</summary>
    public async Task<ProposalDetailsVm?> LoadAsync(int id)
    {
        var p = await _db.ModificationProposals
            .Where(x => x.ProposalId == id)
            .Select(x => new
            {
                x.ProposalId, x.Title, x.ModificationType, x.Rationale, x.CurrentStateSummary, x.ProposedStateSummary,
                x.SubmissionDate, x.CourseCode, x.AssessmentId, x.VersionLabel, x.AcademicYear, x.RevisedForApprovalId,
                x.ProposerId,
                Proposer = x.Proposer.Member.FullName,
                Program = x.Program != null ? x.Program.ProgramName : null,
            })
            .FirstOrDefaultAsync();
        if (p is null) return null;

        var history = await _db.ApprovalRecords
            .Where(a => a.ProposalId == id)
            .OrderBy(a => a.ApprovalId)
            .Select(a => new HistoryRow(a.ApprovalId, a.Decision, a.DecisionLevel, a.Decider.FullName, a.DecisionDate, a.Comments))
            .ToListAsync();

        var latest = history.LastOrDefault();
        string status = ProposalStatus.Compute(latest?.Decision, latest?.Level, latest?.ApprovalId, p.RevisedForApprovalId);

        return new ProposalDetailsVm
        {
            ProposalId = p.ProposalId, Title = p.Title, ModificationType = p.ModificationType, Rationale = p.Rationale,
            CurrentStateSummary = p.CurrentStateSummary, ProposedStateSummary = p.ProposedStateSummary,
            SubmissionDate = p.SubmissionDate, Proposer = p.Proposer, Program = p.Program,
            Version = p.VersionLabel is null ? null : $"{p.VersionLabel} ({p.AcademicYear})",
            CourseCode = p.CourseCode, AssessmentId = p.AssessmentId,
            Status = status, CanRevise = ProposalStatus.IsRevisable(status),
            History = history,
            ProposerId = p.ProposerId,
        };
    }

    /// <summary>Statuses of the given member's proposals, newest first.</summary>
    public async Task<List<ProposalListRow>> ListMineAsync(int memberId)
    {
        var rows = await _db.ModificationProposals
            .Where(x => x.ProposerId == memberId)
            .OrderByDescending(x => x.ProposalId)
            .Select(x => new
            {
                x.ProposalId, x.Title, x.SubmissionDate, x.RevisedForApprovalId,
                Program = x.Program != null ? x.Program.ProgramName : null,
                Latest = x.ApprovalRecords.OrderByDescending(a => a.ApprovalId)
                    .Select(a => new { a.ApprovalId, a.Decision, a.DecisionLevel }).FirstOrDefault(),
            })
            .ToListAsync();

        return rows.Select(r => new ProposalListRow(r.ProposalId, r.Title, r.Program, r.SubmissionDate,
            ProposalStatus.Compute(r.Latest?.Decision, r.Latest?.DecisionLevel, r.Latest?.ApprovalId, r.RevisedForApprovalId))).ToList();
    }

    /// <summary>Server-side own-faculty rule for reviewers (same test as ReviewModificationProposal):
    /// the proposal's program belongs to the faculty, or it has no program and its course sits in one of the faculty's programs.</summary>
    public Task<bool> InReviewerFacultyAsync(int proposalId, int facultyId) =>
        _db.ModificationProposals.AnyAsync(p => p.ProposalId == proposalId &&
            (_db.Programs.Any(pr => pr.ProgramId == p.ProgramId && pr.FacultyId == facultyId) ||
             (p.ProgramId == null && _db.VersionCourses.Any(vc => vc.CourseCode == p.CourseCode &&
                 _db.Programs.Any(pr => pr.ProgramId == vc.ProgramId && pr.FacultyId == facultyId)))));

    /// <summary>Server-side own-faculty rule for deans (same test as DecideOnProposal): the proposer belongs to the dean's faculty.</summary>
    public Task<bool> InDeanFacultyAsync(int proposalId, int deanId) =>
        _db.ModificationProposals.AnyAsync(p => p.ProposalId == proposalId &&
            _db.Faculties.Any(f => f.DeanId == deanId && f.FacultyId == p.Proposer.Member.FacultyId));

    /// <summary>Faculty of a member (every member has one).</summary>
    public Task<int> FacultyOfAsync(int memberId) =>
        _db.AcademicMembers.Where(m => m.MemberId == memberId).Select(m => m.FacultyId).FirstAsync();
}
