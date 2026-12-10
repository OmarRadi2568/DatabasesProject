using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Tool
{
    public int ToolId { get; set; }

    public string ToolName { get; set; } = null!;

    public string? ToolDescription { get; set; }

    public string? Category { get; set; }

    public string ToolStatus { get; set; } = null!;

    public virtual AiTool? AiTool { get; set; }

    public virtual TeachingMethodology? TeachingMethodology { get; set; }

    public virtual ICollection<TrainingRequirement> TrainingRequirements { get; set; } = new List<TrainingRequirement>();

    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();

    public virtual ICollection<InnovationInitiative> Initiatives { get; set; } = new List<InnovationInitiative>();
}
