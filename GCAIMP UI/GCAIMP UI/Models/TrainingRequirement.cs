using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class TrainingRequirement
{
    public int RequirementId { get; set; }

    public string? RequirementDescription { get; set; }

    public string? TargetAudience { get; set; }

    public DateOnly? RequiredByDate { get; set; }

    public bool IsMandatory { get; set; }

    public int InitiativeId { get; set; }

    public int ToolId { get; set; }

    public virtual InnovationInitiative Initiative { get; set; } = null!;

    public virtual Tool Tool { get; set; } = null!;
}
