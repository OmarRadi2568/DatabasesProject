using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Evidence
{
    public int EvidenceId { get; set; }

    public string Title { get; set; } = null!;

    public string? ArtifactType { get; set; }

    public string FilePathOrUrl { get; set; } = null!;

    public DateOnly UploadDate { get; set; }

    public string? EvidenceDescription { get; set; }

    public int InitiativeId { get; set; }

    public int? MilestoneSeqNo { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual InnovationInitiative Initiative { get; set; } = null!;

    public virtual Milestone? Milestone { get; set; }

    public virtual ICollection<AccreditationReview> Reviews { get; set; } = new List<AccreditationReview>();
}
