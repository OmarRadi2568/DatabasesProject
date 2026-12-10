using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AccreditationReview
{
    public int ReviewId { get; set; }

    public string AccreditingBody { get; set; } = null!;

    public string? ReviewType { get; set; }

    public string? ReviewCycle { get; set; }

    public string ReviewStatus { get; set; } = null!;

    public string? Decision { get; set; }

    public DateOnly? SubmissionDate { get; set; }

    public DateOnly? NextReviewDue { get; set; }

    public int ProgramId { get; set; }

    public virtual Program Program { get; set; } = null!;

    public virtual ICollection<OutcomeAssessment> Assessments { get; set; } = new List<OutcomeAssessment>();

    public virtual ICollection<Evidence> Evidences { get; set; } = new List<Evidence>();

    public virtual ICollection<OutcomeMapping> Mappings { get; set; } = new List<OutcomeMapping>();
}
