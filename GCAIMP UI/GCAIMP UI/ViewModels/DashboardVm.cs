namespace GCAIMP_UI.ViewModels;

public class DashboardVm
{
    public string FirstName { get; init; } = "";
    public string Greeting { get; init; } = "Hello";
    public string Today { get; init; } = "";
    public bool IsAdmin { get; init; }

    // Admin figures (zero for other members)
    public int Members { get; init; }
    public int Active { get; init; }
    public int Suspended { get; init; }
    public int Deactivated { get; init; }
    public int PendingFirstLogin { get; init; }
    public int Instructors { get; init; }
    public int TeachingAssistants { get; init; }
    public int Deans { get; init; }
    public int Management { get; init; }
    public int Reviewers { get; init; }
    public List<ActivityItem> Activity { get; init; } = new();

    // Component 3 quick links for the member's roles (Instructor, Reviewer, Dean, Management)
    public List<RoleCard> RoleCards { get; set; } = new();

    public int RoleTotal => Instructors + TeachingAssistants + Deans + Management + Reviewers;
}

public record RoleCard(string Title, string Text, int Count, string Controller, string Action, string Icon);

public record ActivityItem(string Summary, string Type, string Actor, DateTime At);
