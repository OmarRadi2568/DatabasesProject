using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class InitiativeMember
{
    public int InitiativeId { get; set; }

    public int MemberId { get; set; }

    public string MemberRole { get; set; } = null!;

    public virtual InnovationInitiative Initiative { get; set; } = null!;

    public virtual AcademicMember Member { get; set; } = null!;
}
