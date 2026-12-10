using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class OnlineTraining
{
    public int SessionId { get; set; }

    public string? TrainingPlatform { get; set; }

    public string? MeetingLink { get; set; }

    public bool RecordingAvailable { get; set; }

    public virtual TrainingSession Session { get; set; } = null!;
}
