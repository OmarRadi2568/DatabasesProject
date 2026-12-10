namespace GCAIMP_UI.ViewModels;

/// <summary>Everything the member-details page shows, taken from the ViewMemberInfo function.</summary>
public class MemberDetailsVm
{
    public Dictionary<string, object?> Info { get; init; } = new();
    public List<string> AccessScopes { get; init; } = new();

    public string? Text(string column) => Info.TryGetValue(column, out var v) ? v?.ToString() : null;
    public bool Has(string column) => Info.TryGetValue(column, out var v) && v is not null;

    public int MemberId => Convert.ToInt32(Info["MemberID"]);
    public string AccountStatus => Text("AccountStatus") ?? "";
    public bool IsInstructor => Has("InstructorID");
    public bool IsTeachingAssistant => Has("TAID");
}
