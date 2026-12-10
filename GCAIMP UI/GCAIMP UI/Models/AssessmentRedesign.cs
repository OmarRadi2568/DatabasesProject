using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AssessmentRedesign
{
    public int InitiativeId { get; set; }

    public string? AssessmentTypeAffected { get; set; }

    public string? RubricWeightingChanges { get; set; }

    public string? FairnessSafeguards { get; set; }

    public virtual InnovationInitiative Initiative { get; set; } = null!;
}
