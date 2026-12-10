using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class CoreCourse
{
    public string CourseCode { get; set; } = null!;

    public int? DefaultStudySemester { get; set; }

    public string? RequiredForProgram { get; set; }

    public virtual Course CourseCodeNavigation { get; set; } = null!;
}
