using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Course
{
    public string CourseCode { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? CourseDescription { get; set; }

    public int CreditHours { get; set; }

    public string? CourseLevel { get; set; }

    public virtual CoreCourse? CoreCourse { get; set; }

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual ICollection<CourseRequisite> CourseRequisiteCourseCodeNavigations { get; set; } = new List<CourseRequisite>();

    public virtual ICollection<CourseRequisite> CourseRequisiteRequisiteCodeNavigations { get; set; } = new List<CourseRequisite>();

    public virtual ElectiveCourse? ElectiveCourse { get; set; }

    public virtual ICollection<Ilo> Ilos { get; set; } = new List<Ilo>();

    public virtual ICollection<ModificationProposal> ModificationProposals { get; set; } = new List<ModificationProposal>();

    public virtual ICollection<VersionCourse> VersionCourses { get; set; } = new List<VersionCourse>();
}
