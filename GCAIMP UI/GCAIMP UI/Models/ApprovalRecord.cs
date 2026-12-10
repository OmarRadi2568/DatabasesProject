using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class ApprovalRecord
{
    public int ApprovalId { get; set; }

    public string Decision { get; set; } = null!;

    public string DecisionLevel { get; set; } = null!;

    public DateOnly DecisionDate { get; set; }

    public string? Comments { get; set; }

    public int DeciderId { get; set; }

    public int? ProposalId { get; set; }

    public int? InitiativeId { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual AcademicMember Decider { get; set; } = null!;

    public virtual InnovationInitiative? Initiative { get; set; }

    public virtual ModificationProposal? Proposal { get; set; }
}
