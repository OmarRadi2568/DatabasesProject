using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public string MessageContent { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public string? Urgency { get; set; }

    public string? Category { get; set; }

    public virtual ICollection<NotificationRecipient> NotificationRecipients { get; set; } = new List<NotificationRecipient>();
}
