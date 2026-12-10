using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class MethodologyChange
{
    public int InitiativeId { get; set; }

    public string? PedagogicalApproach { get; set; }

    public string? DeliveryChange { get; set; }

    public string? ReferenceFramework { get; set; }

    public virtual InnovationInitiative Initiative { get; set; } = null!;
}
