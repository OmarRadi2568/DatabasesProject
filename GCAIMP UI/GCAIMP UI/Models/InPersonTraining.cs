using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class InPersonTraining
{
    public int SessionId { get; set; }

    public string? Venue { get; set; }

    public string? Campus { get; set; }

    public string? RequiredEquipment { get; set; }

    public virtual TrainingSession Session { get; set; } = null!;
}
