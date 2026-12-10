using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class UniversityManagement
{
    public int MemberId { get; set; }

    public string? ManagementTitle { get; set; }

    public string? DecisionAuthorityLevel { get; set; }

    public string? GovernanceScope { get; set; }

    public virtual AcademicMember Member { get; set; } = null!;
}
