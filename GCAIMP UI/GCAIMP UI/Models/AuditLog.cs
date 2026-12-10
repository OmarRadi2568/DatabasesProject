using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AuditLog
{
    public int LogId { get; set; }

    public string ActionType { get; set; } = null!;

    public DateTime LoggedAt { get; set; }

    public string? ChangeSummary { get; set; }

    public int ActorId { get; set; }

    public int? ProposalId { get; set; }

    public int? ApprovalId { get; set; }

    public int? InitiativeId { get; set; }

    public int? AssessmentId { get; set; }

    public int? EvidenceId { get; set; }

    public virtual AcademicMember Actor { get; set; } = null!;

    public virtual ApprovalRecord? Approval { get; set; }

    public virtual OutcomeAssessment? Assessment { get; set; }

    public virtual Evidence? Evidence { get; set; }

    public virtual InnovationInitiative? Initiative { get; set; }

    public virtual ModificationProposal? Proposal { get; set; }
}
