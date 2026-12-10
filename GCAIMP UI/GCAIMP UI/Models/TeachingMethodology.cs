using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class TeachingMethodology
{
    public int ToolId { get; set; }

    public string? OriginatingFramework { get; set; }

    public string? ReferenceSource { get; set; }

    public string? RequiredResources { get; set; }

    public virtual Tool Tool { get; set; } = null!;
}
