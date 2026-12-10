using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class OutcomeMapping
{
    public int MappingId { get; set; }

    public string CoverageLevel { get; set; } = null!;

    public bool IsAssessmentPoint { get; set; }

    public string MappingStatus { get; set; } = null!;

    public string CourseCode { get; set; } = null!;

    public string Ilocode { get; set; } = null!;

    public int ProgramId { get; set; }

    public string Plocode { get; set; } = null!;

    public virtual Ilo Ilo { get; set; } = null!;

    public virtual ICollection<OutcomeAssessment> OutcomeAssessments { get; set; } = new List<OutcomeAssessment>();

    public virtual Plo Plo { get; set; } = null!;

    public virtual ICollection<AccreditationReview> Reviews { get; set; } = new List<AccreditationReview>();
}
