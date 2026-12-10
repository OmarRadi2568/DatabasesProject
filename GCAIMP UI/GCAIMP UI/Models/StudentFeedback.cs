using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class StudentFeedback
{
    public int FeedbackId { get; set; }

    public int Rating { get; set; }

    public string? FeedbackComment { get; set; }

    public string? CategorySentiment { get; set; }

    public string? CollectionMethod { get; set; }

    public int InitiativeId { get; set; }

    public int SemesterId { get; set; }

    public virtual InnovationInitiative Initiative { get; set; } = null!;

    public virtual Semester Semester { get; set; } = null!;
}
