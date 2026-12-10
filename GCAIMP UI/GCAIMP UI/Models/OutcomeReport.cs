using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class OutcomeReport
{
    public int ReportId { get; set; }

    public string MetricType { get; set; } = null!;

    public decimal? QuantitativeValue { get; set; }

    public decimal? BaselineValue { get; set; }

    public string? QualitativeSummary { get; set; }

    public int InitiativeId { get; set; }

    public int SemesterId { get; set; }

    public virtual InnovationInitiative Initiative { get; set; } = null!;

    public virtual Semester Semester { get; set; } = null!;
}
