using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class CurriculumReviewer
{
    public int MemberId { get; set; }

    public string? ReviewDomain { get; set; }

    public string? ReviewAuthorityLevel { get; set; }

    public virtual AcademicMember Member { get; set; } = null!;

    public virtual ICollection<ReviewerCommittee> ReviewerCommittees { get; set; } = new List<ReviewerCommittee>();
}
