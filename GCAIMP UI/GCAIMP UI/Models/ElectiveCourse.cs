using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class ElectiveCourse
{
    public string CourseCode { get; set; } = null!;

    public string? ElectivePool { get; set; }

    public string? MinSelectionRule { get; set; }

    public virtual Course CourseCodeNavigation { get; set; } = null!;
}
