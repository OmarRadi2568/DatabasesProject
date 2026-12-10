using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class CurriculumVersion
{
    public int ProgramId { get; set; }

    public string VersionLabel { get; set; } = null!;

    public string AcademicYear { get; set; } = null!;

    public string? EffectivePeriod { get; set; }

    public string VersionStatus { get; set; } = null!;

    public DateOnly? ApprovalDate { get; set; }

    public virtual ICollection<ModificationProposal> ModificationProposals { get; set; } = new List<ModificationProposal>();

    public virtual Program Program { get; set; } = null!;

    public virtual ICollection<VersionCourse> VersionCourses { get; set; } = new List<VersionCourse>();
}
