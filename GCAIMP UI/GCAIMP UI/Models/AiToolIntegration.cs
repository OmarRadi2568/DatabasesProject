using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AiToolIntegration
{
    public int InitiativeId { get; set; }

    public string? IntegrationObjective { get; set; }

    public string? ToolCategory { get; set; }

    public string? DataPrivacyNotes { get; set; }

    public string? AcademicIntegrityNotes { get; set; }

    public virtual InnovationInitiative Initiative { get; set; } = null!;
}
