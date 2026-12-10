using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class TrainingSession
{
    public int SessionId { get; set; }

    public string Title { get; set; } = null!;

    public string? Topic { get; set; }

    public string? SessionDescription { get; set; }

    public DateOnly SessionDate { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Trainer { get; set; }

    public int Capacity { get; set; }

    public string SessionStatus { get; set; } = null!;

    public int ToolId { get; set; }

    public virtual InPersonTraining? InPersonTraining { get; set; }

    public virtual OnlineTraining? OnlineTraining { get; set; }

    public virtual Tool Tool { get; set; } = null!;

    public virtual ICollection<AcademicMember> Members { get; set; } = new List<AcademicMember>();
}
