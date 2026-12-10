using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Milestone
{
    public int InitiativeId { get; set; }

    public int SeqNo { get; set; }

    public string Title { get; set; } = null!;

    public string? MilestoneDescription { get; set; }

    public DateOnly DueDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public string MilestoneStatus { get; set; } = null!;

    public virtual ICollection<Evidence> Evidences { get; set; } = new List<Evidence>();

    public virtual InnovationInitiative Initiative { get; set; } = null!;
}
