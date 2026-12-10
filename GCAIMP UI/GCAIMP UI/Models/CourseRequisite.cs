using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class CourseRequisite
{
    public string CourseCode { get; set; } = null!;

    public string RequisiteCode { get; set; } = null!;

    public string RequisiteType { get; set; } = null!;

    public virtual Course CourseCodeNavigation { get; set; } = null!;

    public virtual Course RequisiteCodeNavigation { get; set; } = null!;
}
