using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class ReviewerCommittee
{
    public int MemberId { get; set; }

    public string CommitteeMembership { get; set; } = null!;

    public virtual CurriculumReviewer Member { get; set; } = null!;
}
