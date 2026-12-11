using System.ComponentModel.DataAnnotations;

namespace GCAIMP_UI.ViewModels;

// =====================================================================
// Component 5: Notifications, Accreditation & Dashboards (plan.md C5-1 to C5-14)
// =====================================================================

/// <summary>Fixed lists used by the Component 5 forms. Values are checked in C# before a procedure runs.</summary>
public static class C5Lists
{
    // C5-3: broadcast form.
    public static readonly string[] Urgencies = { "Low", "Normal", "High" };
    public static readonly string[] Categories = { "Announcement", "Training", "Accreditation", "Deadline", "General" };

    /// <summary>Target roles: value = the name BroadcastNotification expects, text = what the page shows.</summary>
    public static readonly (string Value, string Text)[] TargetRoles =
    {
        ("Instructor", "Instructors"),
        ("Teaching Assistant", "Teaching Assistants"),
        ("Dean", "Deans"),
        ("Management", "University Management"),
        ("Curriculum Reviewer", "Curriculum Reviewers"),
    };

    // C5-6: accreditation reviews.
    public static readonly string[] Statuses = { "Open", "Under Review", "Submitted", "Completed" };
    public static readonly string[] Decisions = { "Accredited", "Accredited with Conditions", "Not Accredited", "Deferred" };
    public static readonly string[] ReviewTypes = { "Program Accreditation", "Interim Review" };
    public static readonly string[] Cycles = { "Annual", "5 years", "6 years" };

    /// <summary>Statuses that need a submission date (C5-7).</summary>
    public static readonly string[] NeedSubmissionDate = { "Under Review", "Submitted", "Completed" };

    public static string UrgencyPill(string? urgency) => urgency switch
    {
        "High" => "pill-bad",
        "Normal" => "pill-info",
        _ => "pill-wait",
    };

    public static string StatusPill(string? status) => status switch
    {
        "Completed" => "pill-ok",
        "Submitted" => "pill-info",
        "Under Review" => "pill-warn",
        _ => "pill-wait",
    };
}

public class BroadcastVm
{
    [Display(Name = "Message")]
    [Required(ErrorMessage = "Write the announcement. It cannot be empty.")]
    [StringLength(1000, ErrorMessage = "The message is too long: at most 1000 characters. Shorten it.")]
    public string? Message { get; set; }

    [Display(Name = "Send to")]
    [Required(ErrorMessage = "Choose the role that receives the announcement.")]
    public string? TargetRole { get; set; }

    [Display(Name = "Urgency")]
    [Required(ErrorMessage = "Choose an urgency.")]
    public string? Urgency { get; set; } = "Normal";

    [Display(Name = "Category")]
    [Required(ErrorMessage = "Choose a category.")]
    public string? Category { get; set; } = "Announcement";
}

public record NotificationRow(int Id, string Message, DateTime CreatedAt, string? Urgency, string? Category, bool Read);

public class NotificationsVm
{
    public bool UnreadOnly { get; init; }
    public int AllCount { get; init; }
    public int UnreadCount { get; init; }
    public List<NotificationRow> Rows { get; init; } = new();
}

public class OpenReviewVm
{
    [Display(Name = "Program")]
    [Required(ErrorMessage = "Choose the program to review.")]
    public int? ProgramId { get; set; }

    [Display(Name = "Accrediting body")]
    [Required(ErrorMessage = "Enter the accrediting body, for example ABET.")]
    [StringLength(150, ErrorMessage = "The accrediting body is too long: at most 150 characters.")]
    public string? AccreditingBody { get; set; }

    [Display(Name = "Review type")]
    [Required(ErrorMessage = "Choose the review type.")]
    public string? ReviewType { get; set; }

    [Display(Name = "Review cycle")]
    [Required(ErrorMessage = "Choose the review cycle.")]
    public string? ReviewCycle { get; set; }

    [Display(Name = "Next review due")]
    [Required(ErrorMessage = "Enter the date the next review is due.")]
    [DataType(DataType.Date)]
    public DateOnly? NextReviewDue { get; set; }
}

public class UpdateReviewVm
{
    public int ReviewId { get; set; }

    [Display(Name = "Status")]
    [Required(ErrorMessage = "Choose a status.")]
    public string? Status { get; set; }

    [Display(Name = "Decision")]
    public string? Decision { get; set; }

    [Display(Name = "Submission date")]
    [DataType(DataType.Date)]
    public DateOnly? SubmissionDate { get; set; }
}

public record ReviewRow(int ReviewId, int ProgramId, string Program, string AccreditingBody, string? ReviewType, string? ReviewCycle,
    string Status, string? Decision, DateOnly? SubmissionDate, DateOnly? NextReviewDue, int Mappings);

public class ReviewDetailsVm
{
    public ReviewRow Review { get; init; } = null!;
    public int NewApprovedMappings { get; init; }
    public List<Dictionary<string, object?>> Pack { get; init; } = new();
}

public class FacultyDashboardVm
{
    public string Faculty { get; init; } = "";
    public string Semester { get; init; } = "";
    public int ActiveInitiatives { get; init; }
    public int PendingApprovals { get; init; }
    public int OverdueMilestones { get; init; }
    public decimal? PercentMet { get; init; }
    public int? TurnaroundDays { get; init; }
}

public record UniversityRow(string Faculty, int Draft, int PendingApproval, int Approved, int Rejected, int ReturnedForRevision,
    int Escalated, int InProgress, int Completed, decimal ApprovalRate, decimal? AverageRating)
{
    public int Total => Draft + PendingApproval + Approved + Rejected + ReturnedForRevision + Escalated + InProgress + Completed;
}

public class UniversityDashboardVm
{
    public string Semester { get; init; } = "";
    public List<UniversityRow> Rows { get; init; } = new();
    public List<Dictionary<string, object?>> Accreditation { get; init; } = new();
    public List<Dictionary<string, object?>> StatsByType { get; init; } = new();
}

public record ToolRow(string Tool, int Initiatives, int Faculties, int TrainedMembers);
