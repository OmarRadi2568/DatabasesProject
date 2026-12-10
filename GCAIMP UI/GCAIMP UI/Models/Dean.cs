using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Dean
{
    public int MemberId { get; set; }

    public string? ApprovalAuthorityScope { get; set; }

    public virtual Faculty? Faculty { get; set; }

    public virtual AcademicMember Member { get; set; } = null!;

    public virtual ICollection<Semester> Semesters { get; set; } = new List<Semester>();
}
