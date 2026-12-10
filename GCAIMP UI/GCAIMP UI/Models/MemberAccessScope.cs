using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class MemberAccessScope
{
    public int MemberId { get; set; }

    public string AccessScope { get; set; } = null!;

    public virtual AcademicMember Member { get; set; } = null!;
}
