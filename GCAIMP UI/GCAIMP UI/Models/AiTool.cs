using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AiTool
{
    public int ToolId { get; set; }

    public string? ToolProvider { get; set; }

    public string? ModelVersion { get; set; }

    public string? LicenseType { get; set; }

    public string? HostingMode { get; set; }

    public string? CostModel { get; set; }

    public virtual Tool Tool { get; set; } = null!;
}
