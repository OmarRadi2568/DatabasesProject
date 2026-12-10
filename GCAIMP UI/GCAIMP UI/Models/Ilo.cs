using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Ilo
{
    public string CourseCode { get; set; } = null!;

    public string Ilocode { get; set; } = null!;

    public string Ilostatement { get; set; } = null!;

    public string? CognitiveLevel { get; set; }

    public virtual Course CourseCodeNavigation { get; set; } = null!;

    public virtual ICollection<OutcomeAssessment> OutcomeAssessments { get; set; } = new List<OutcomeAssessment>();

    public virtual ICollection<OutcomeMapping> OutcomeMappings { get; set; } = new List<OutcomeMapping>();
}
