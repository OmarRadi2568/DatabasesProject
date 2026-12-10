using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class VersionCourse
{
    public int ProgramId { get; set; }

    public string VersionLabel { get; set; } = null!;

    public string AcademicYear { get; set; } = null!;

    public string CourseCode { get; set; } = null!;

    public int StudySemesterNo { get; set; }

    public bool IsMandatory { get; set; }

    public virtual Course CourseCodeNavigation { get; set; } = null!;

    public virtual CurriculumVersion CurriculumVersion { get; set; } = null!;
}
