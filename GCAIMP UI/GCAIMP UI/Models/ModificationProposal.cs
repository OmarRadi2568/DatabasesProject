using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class ModificationProposal
{
    public int ProposalId { get; set; }

    public string Title { get; set; } = null!;

    public string? Rationale { get; set; }

    public string? ModificationType { get; set; }

    public string? CurrentStateSummary { get; set; }

    public string? ProposedStateSummary { get; set; }

    public DateOnly SubmissionDate { get; set; }

    public int ProposerId { get; set; }

    public string? CourseCode { get; set; }

    public int? ProgramId { get; set; }

    public string? VersionLabel { get; set; }

    public string? AcademicYear { get; set; }

    public int? AssessmentId { get; set; }

    /// <summary>Milestone 3: the 'Returned for Revision' approval this proposal was last revised for.</summary>
    public int? RevisedForApprovalId { get; set; }

    public virtual ICollection<ApprovalRecord> ApprovalRecords { get; set; } = new List<ApprovalRecord>();

    public virtual OutcomeAssessment? Assessment { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual Course? CourseCodeNavigation { get; set; }

    public virtual CurriculumVersion? CurriculumVersion { get; set; }

    public virtual Program? Program { get; set; }

    public virtual AcademicInstructor Proposer { get; set; } = null!;
}
