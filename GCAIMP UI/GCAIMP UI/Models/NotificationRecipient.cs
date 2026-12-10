using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class NotificationRecipient
{
    public int NotificationId { get; set; }

    public int MemberId { get; set; }

    public bool ReadStatus { get; set; }

    public virtual AcademicMember Member { get; set; } = null!;

    public virtual Notification Notification { get; set; } = null!;
}
