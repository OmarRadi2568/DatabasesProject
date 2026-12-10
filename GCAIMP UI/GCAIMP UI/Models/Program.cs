using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Program
{
    public int ProgramId { get; set; }

    public string ProgramName { get; set; } = null!;

    public string? DegreeLevel { get; set; }

    public int? TotalCreditHours { get; set; }

    public string? StandardDuration { get; set; }

    public string? ProgramDescription { get; set; }

    public int FacultyId { get; set; }

    public virtual ICollection<AccreditationReview> AccreditationReviews { get; set; } = new List<AccreditationReview>();

    public virtual ICollection<CurriculumVersion> CurriculumVersions { get; set; } = new List<CurriculumVersion>();

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<ModificationProposal> ModificationProposals { get; set; } = new List<ModificationProposal>();

    public virtual ICollection<Plo> Plos { get; set; } = new List<Plo>();
}
