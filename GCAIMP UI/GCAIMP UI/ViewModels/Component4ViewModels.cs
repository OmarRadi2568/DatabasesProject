using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GCAIMP_UI.ViewModels;

// ===================== Component 4: Innovation Initiatives & Training =====================

/// <summary>Fixed lists and theme helpers for Component 4.</summary>
public static class C4Lists
{
    public const string AiType = "AI tool integration";
    public const string MethodType = "Methodology change";
    public const string RedesignType = "Assessment redesign";
    public static readonly string[] InitiativeTypes = { AiType, MethodType, RedesignType };

    /// <summary>Statuses an instructor can set by hand; Completed goes through "Mark completed" (C4-3).</summary>
    public static readonly string[] MilestoneStatuses = { "Pending", "In Progress", "Delayed" };

    public static readonly string[] ArtifactTypes = { "Report", "Survey", "Video", "Notes", "Document", "Presentation", "Dataset", "Other" };

    public static readonly string[] SessionModes = { "Online", "In Person" };

    /// <summary>Tool statuses a dean may schedule training for (C4-8).</summary>
    public static readonly string[] SchedulableToolStatuses = { "Approved", "Under Review" };

    /// <summary>Initiative statuses in which milestones and evidence can still change (C4-3, C4-4).</summary>
    public static bool IsOpen(string status) => status is not ("Rejected" or "Completed");

    /// <summary>Statuses from which the submitter may request the dean's approval (C4-5).</summary>
    public static bool CanRequest(string status) => status is "Draft" or "Returned for Revision";

    public static string InitiativePill(string status) => "pill " + status switch
    {
        "Approved" or "In Progress" or "Completed" => "pill-ok",
        "Rejected" => "pill-bad",
        "Returned for Revision" => "pill-warn",
        "Pending Approval" or "Escalated" => "pill-info",
        _ => "pill-wait",
    };

    public static string MilestonePill(string status, bool overdue) => "pill " + (overdue ? "pill-bad" : status switch
    {
        "Completed" => "pill-ok",
        "In Progress" => "pill-info",
        "Delayed" => "pill-warn",
        _ => "pill-wait",
    });

    public static string D(DateOnly d) => d.ToString("d MMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-GB"));
    public static string D(DateOnly? d) => d is null ? "—" : D(d.Value);
}

/// <summary>The type of an initiative and its own fields (AddAIToolIntegration / AddMethodologyChange / AddAssessmentRedesign).</summary>
public class InitiativeTypeVm : IValidatableObject
{
    public int InitiativeId { get; set; }

    [Display(Name = "Initiative type")]
    [Required(ErrorMessage = "Choose the initiative type.")]
    public string? InitiativeType { get; set; }

    // AI tool integration
    [Display(Name = "Integration objective"), StringLength(1000, ErrorMessage = "The objective can be at most 1000 characters.")]
    public string? IntegrationObjective { get; set; }
    [Display(Name = "Tool category"), StringLength(50, ErrorMessage = "The tool category can be at most 50 characters.")]
    public string? ToolCategory { get; set; }
    [Display(Name = "Data privacy notes"), StringLength(1000, ErrorMessage = "Data privacy notes can be at most 1000 characters.")]
    public string? DataPrivacyNotes { get; set; }
    [Display(Name = "Academic integrity notes"), StringLength(1000, ErrorMessage = "Academic integrity notes can be at most 1000 characters.")]
    public string? AcademicIntegrityNotes { get; set; }

    // Methodology change
    [Display(Name = "Pedagogical approach"), StringLength(150, ErrorMessage = "The pedagogical approach can be at most 150 characters.")]
    public string? PedagogicalApproach { get; set; }
    [Display(Name = "Delivery change"), StringLength(1000, ErrorMessage = "The delivery change can be at most 1000 characters.")]
    public string? DeliveryChange { get; set; }
    [Display(Name = "Reference framework"), StringLength(150, ErrorMessage = "The reference framework can be at most 150 characters.")]
    public string? ReferenceFramework { get; set; }

    // Assessment redesign
    [Display(Name = "Assessment type affected"), StringLength(50, ErrorMessage = "The assessment type can be at most 50 characters.")]
    public string? AssessmentTypeAffected { get; set; }
    [Display(Name = "Rubric / weighting changes"), StringLength(1000, ErrorMessage = "Rubric and weighting changes can be at most 1000 characters.")]
    public string? RubricWeightingChanges { get; set; }
    [Display(Name = "Fairness safeguards"), StringLength(1000, ErrorMessage = "Fairness safeguards can be at most 1000 characters.")]
    public string? FairnessSafeguards { get; set; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (InitiativeType is null) yield break;
        if (!C4Lists.InitiativeTypes.Contains(InitiativeType, StringComparer.Ordinal))
        {
            yield return new ValidationResult("Choose one of the listed types: AI tool integration, Methodology change or Assessment redesign.", new[] { nameof(InitiativeType) });
            yield break;
        }
        if (InitiativeType == C4Lists.AiType)
        {
            if (string.IsNullOrWhiteSpace(IntegrationObjective))
                yield return new ValidationResult("Enter the integration objective: what the AI tool should achieve.", new[] { nameof(IntegrationObjective) });
            if (string.IsNullOrWhiteSpace(ToolCategory))
                yield return new ValidationResult("Enter the tool category, for example Generative AI or Tutoring.", new[] { nameof(ToolCategory) });
            if (string.IsNullOrWhiteSpace(DataPrivacyNotes))
                yield return new ValidationResult("Enter the data privacy notes: what student data the tool sees.", new[] { nameof(DataPrivacyNotes) });
            if (string.IsNullOrWhiteSpace(AcademicIntegrityNotes))
                yield return new ValidationResult("Enter the academic integrity notes: how misuse will be prevented.", new[] { nameof(AcademicIntegrityNotes) });
        }
        if (InitiativeType == C4Lists.MethodType)
        {
            if (string.IsNullOrWhiteSpace(PedagogicalApproach))
                yield return new ValidationResult("Enter the pedagogical approach.", new[] { nameof(PedagogicalApproach) });
            if (string.IsNullOrWhiteSpace(DeliveryChange))
                yield return new ValidationResult("Describe how the delivery changes.", new[] { nameof(DeliveryChange) });
            if (string.IsNullOrWhiteSpace(ReferenceFramework))
                yield return new ValidationResult("Enter the reference framework, for example Bloom's taxonomy.", new[] { nameof(ReferenceFramework) });
        }
        if (InitiativeType == C4Lists.RedesignType)
        {
            if (string.IsNullOrWhiteSpace(AssessmentTypeAffected))
                yield return new ValidationResult("Enter the assessment type affected.", new[] { nameof(AssessmentTypeAffected) });
            if (string.IsNullOrWhiteSpace(RubricWeightingChanges))
                yield return new ValidationResult("Describe the rubric or weighting changes.", new[] { nameof(RubricWeightingChanges) });
            if (string.IsNullOrWhiteSpace(FairnessSafeguards))
                yield return new ValidationResult("Describe the fairness safeguards: how students are treated equally.", new[] { nameof(FairnessSafeguards) });
        }
    }
}

/// <summary>I-a: register an initiative for one of my current or future offerings (C4-2).</summary>
public class RegisterInitiativeVm : InitiativeTypeVm
{
    [Required(ErrorMessage = "Enter a title."), StringLength(150, ErrorMessage = "The title can be at most 150 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Describe the initiative."), StringLength(1000, ErrorMessage = "The description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Explain the motivation."), StringLength(1000, ErrorMessage = "The motivation can be at most 1000 characters.")]
    public string? Motivation { get; set; }

    /// <summary>"CourseCode|SemesterID|SectionID" of one of my offerings.</summary>
    [Display(Name = "Course offering")]
    [Required(ErrorMessage = "Choose one of your course offerings.")]
    public string? OfferingKey { get; set; }

    [Display(Name = "Implementation deadline")]
    [Required(ErrorMessage = "Choose the implementation deadline.")]
    public DateOnly? ImplementationDeadline { get; set; }

    [Display(Name = "Target start semester")]
    public int? TargetStartSemesterId { get; set; }

    [Display(Name = "Linked unmet assessment (optional)")]
    public int? AssessmentId { get; set; }
}

public class AddMilestoneVm
{
    public int InitiativeId { get; set; }

    [Required(ErrorMessage = "Enter a title."), StringLength(150, ErrorMessage = "The title can be at most 150 characters.")]
    public string Title { get; set; } = "";

    [StringLength(1000, ErrorMessage = "The description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Display(Name = "Due date")]
    [Required(ErrorMessage = "Choose the due date.")]
    public DateOnly? DueDate { get; set; }
}

public class CompleteMilestoneVm
{
    public int InitiativeId { get; set; }
    public int SeqNo { get; set; }

    [Display(Name = "Completion date")]
    [Required(ErrorMessage = "Choose the completion date.")]
    public DateOnly? CompletionDate { get; set; }
}

/// <summary>I-c: evidence is either a file or a link, never both (C4-4).</summary>
public class UploadEvidenceVm : IValidatableObject
{
    public const long MaxBytes = 10 * 1024 * 1024;

    public int InitiativeId { get; set; }

    [Required(ErrorMessage = "Enter a title."), StringLength(150, ErrorMessage = "The title can be at most 150 characters.")]
    public string Title { get; set; } = "";

    [Display(Name = "Artifact type")]
    [Required(ErrorMessage = "Choose the artifact type.")]
    public string? ArtifactType { get; set; }

    [Display(Name = "Link (http or https)")]
    [StringLength(1000, ErrorMessage = "The link can be at most 1000 characters.")]
    public string? Link { get; set; }

    public IFormFile? File { get; set; }

    [StringLength(1000, ErrorMessage = "The description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Display(Name = "Milestone (optional)")]
    public int? MilestoneSeqNo { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (ArtifactType != null && !C4Lists.ArtifactTypes.Contains(ArtifactType, StringComparer.Ordinal))
            yield return new ValidationResult("Choose one of the listed artifact types.", new[] { nameof(ArtifactType) });
        bool hasLink = !string.IsNullOrWhiteSpace(Link);
        bool hasFile = File is not null;
        if (hasLink && hasFile)
            yield return new ValidationResult("Give either a file or a link, not both. Clear one of them.", new[] { nameof(Link) });
        else if (!hasLink && !hasFile)
            yield return new ValidationResult("Choose a file to upload or paste a link.", new[] { nameof(Link) });
        else if (hasLink && !(Uri.TryCreate(Link!.Trim(), UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps)))
            yield return new ValidationResult("The link must be a full web address starting with http:// or https://.", new[] { nameof(Link) });
    }
}

public record MyInitiativeRow(int InitiativeId, string Title, string MyRole, string Status, DateOnly? Deadline, decimal Completion = 0m)
{
    public bool IsSubmitter => MyRole == "Submitter";
}

public record MilestoneRow(int SeqNo, string Title, DateOnly DueDate, DateOnly? CompletionDate, string Status, bool IsOverdue);

public record EvidenceRow(int EvidenceId, string Title, string Link, string? ArtifactType, string? Milestone, DateOnly UploadDate)
{
    public bool IsFile => Link.StartsWith("/uploads/", StringComparison.Ordinal);
}

/// <summary>Everything shown on an initiative's page (I-e) and on the dean's decision page (I-f).</summary>
public class InitiativePageVm
{
    public int InitiativeId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? Motivation { get; set; }
    public string Status { get; set; } = "";
    public string Offering { get; set; } = "";
    public string Faculty { get; set; } = "";
    public int SubmitterId { get; set; }
    public string Submitter { get; set; } = "";
    public DateOnly RegistrationDate { get; set; }
    public DateOnly? Deadline { get; set; }
    public string? TargetStart { get; set; }
    public int? AssessmentId { get; set; }
    public List<string> Types { get; set; } = new();
    public decimal Completion { get; set; }
    public List<MilestoneRow> Milestones { get; set; } = new();
    public List<EvidenceRow> Evidence { get; set; } = new();
    public List<HistoryRow> History { get; set; } = new();

    /// <summary>True when the viewer registered it (and may manage it).</summary>
    public bool IsOwner { get; set; }

    public bool CanManage => IsOwner && C4Lists.IsOpen(Status);
    public bool CanRequest => IsOwner && C4Lists.CanRequest(Status);
    public HistoryRow? LastReturn => Status == "Returned for Revision" ? History.LastOrDefault(h => h.Decision == "Returned for Revision") : null;
}

/// <summary>I-f: the dean's four outcomes (C4-7). "Escalated" goes through EscalateToUniversity.</summary>
public class InitiativeDecisionVm : IValidatableObject
{
    public const string Escalate = "Escalated";
    public static readonly (string Value, string Label)[] Choices =
    {
        ("Approved", "Approve"), ("Rejected", "Reject"), ("Returned for Revision", "Return for revision"), (Escalate, "Escalate to University Management"),
    };

    public int ItemId { get; set; }

    [Required(ErrorMessage = "Choose a decision.")]
    public string? Decision { get; set; }

    [StringLength(1000, ErrorMessage = "Comments can be at most 1000 characters.")]
    public string? Comments { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Decision != null && !Choices.Any(c => c.Value == Decision))
            yield return new ValidationResult("Choose Approve, Reject, Return for revision or Escalate.", new[] { nameof(Decision) });
        else if (Decision != null && Decision != "Approved" && string.IsNullOrWhiteSpace(Comments))
            yield return new ValidationResult(Decision == Escalate
                ? "Comments are required when you escalate. Explain what University Management must decide."
                : "Comments are required when you reject or return. Explain the reason or what must change.", new[] { nameof(Comments) });
    }
}

public record FacultyInitiativeRow(int InitiativeId, string Title, string Offering, string Submitter, DateOnly? Deadline, string Status);

// ---------- Training ----------

/// <summary>T-a: a dean schedules a session for a tool (C4-8).</summary>
public class ScheduleSessionVm : IValidatableObject
{
    [Display(Name = "Tool")]
    [Required(ErrorMessage = "Choose the tool.")]
    public int? ToolId { get; set; }

    [Required(ErrorMessage = "Enter a title."), StringLength(150, ErrorMessage = "The title can be at most 150 characters.")]
    public string Title { get; set; } = "";

    [StringLength(150, ErrorMessage = "The topic can be at most 150 characters.")]
    public string? Topic { get; set; }

    [StringLength(1000, ErrorMessage = "The description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Display(Name = "Session date")]
    [Required(ErrorMessage = "Choose the session date.")]
    public DateOnly? SessionDate { get; set; }

    [Display(Name = "Duration (minutes, optional)")]
    [Range(1, int.MaxValue, ErrorMessage = "The duration must be a whole number of minutes above 0.")]
    public int? DurationMinutes { get; set; }

    [StringLength(150, ErrorMessage = "The trainer can be at most 150 characters.")]
    public string? Trainer { get; set; }

    [Required(ErrorMessage = "Enter the capacity.")]
    [Range(1, int.MaxValue, ErrorMessage = "The capacity must be a whole number above 0.")]
    public int? Capacity { get; set; }

    [Required(ErrorMessage = "Choose Online or In Person.")]
    public string? Mode { get; set; }

    [StringLength(50, ErrorMessage = "The platform can be at most 50 characters.")]
    public string? Platform { get; set; }

    [Display(Name = "Meeting link")]
    [StringLength(1000, ErrorMessage = "The meeting link can be at most 1000 characters.")]
    public string? MeetingLink { get; set; }

    [Display(Name = "A recording will be available")]
    public bool RecordingAvailable { get; set; }

    [StringLength(150, ErrorMessage = "The venue can be at most 150 characters.")]
    public string? Venue { get; set; }

    [StringLength(50, ErrorMessage = "The campus can be at most 50 characters.")]
    public string? Campus { get; set; }

    [Display(Name = "Required equipment")]
    [StringLength(1000, ErrorMessage = "Required equipment can be at most 1000 characters.")]
    public string? RequiredEquipment { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (SessionDate is DateOnly d && d < DateOnly.FromDateTime(DateTime.Today))
            yield return new ValidationResult("The session date is in the past. Choose today or a later date.", new[] { nameof(SessionDate) });
        if (Mode != null && !C4Lists.SessionModes.Contains(Mode, StringComparer.Ordinal))
            yield return new ValidationResult("Choose Online or In Person.", new[] { nameof(Mode) });
        if (Mode == "Online")
        {
            if (string.IsNullOrWhiteSpace(MeetingLink))
                yield return new ValidationResult("An online session needs a meeting link.", new[] { nameof(MeetingLink) });
            else if (!(Uri.TryCreate(MeetingLink.Trim(), UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps)))
                yield return new ValidationResult("The meeting link must be a full web address starting with http:// or https://.", new[] { nameof(MeetingLink) });
        }
        if (Mode == "In Person" && string.IsNullOrWhiteSpace(Venue))
            yield return new ValidationResult("An in-person session needs a venue.", new[] { nameof(Venue) });
    }
}

public record UpcomingSessionRow(int SessionId, string Title, DateOnly SessionDate, string? Mode, string? Trainer, int RemainingSeats, bool Registered);

public class SessionDetailsVm
{
    public int SessionId { get; set; }
    public string Title { get; set; } = "";
    public string? Topic { get; set; }
    public string? Description { get; set; }
    public DateOnly SessionDate { get; set; }
    public int? DurationMinutes { get; set; }
    public string? Trainer { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; } = "";
    public int ToolId { get; set; }
    public string Tool { get; set; } = "";
    public string Mode { get; set; } = "";
    public string? Platform { get; set; }
    public string? MeetingLink { get; set; }
    public bool RecordingAvailable { get; set; }
    public string? Venue { get; set; }
    public string? Campus { get; set; }
    public string? RequiredEquipment { get; set; }
    public int RemainingSeats { get; set; }
    public bool Registered { get; set; }
    /// <summary>Filled for deans only (ViewTrainingAttendance).</summary>
    public List<(string Name, string? Rank, string Email)>? Attendees { get; set; }

    public bool IsPast => SessionDate < DateOnly.FromDateTime(DateTime.Today);
    public bool CanRegister => !Registered && Status == "Scheduled" && !IsPast && RemainingSeats > 0;
    public bool CanCancel => Registered && SessionDate > DateOnly.FromDateTime(DateTime.Today);
}

public record MyTrainingRow(int SessionId, string Title, string Tool, DateOnly SessionDate, string? Mode, string Status);
public record PendingTrainingRow(string Initiative, string? Requirement, string Tool, DateOnly? RequiredBy);

public class MyTrainingsVm
{
    public List<MyTrainingRow> Upcoming { get; set; } = new();
    public List<MyTrainingRow> Attended { get; set; } = new();
    public List<PendingTrainingRow> Pending { get; set; } = new();
    public Dictionary<string, int> PendingToolIds { get; set; } = new();
}
