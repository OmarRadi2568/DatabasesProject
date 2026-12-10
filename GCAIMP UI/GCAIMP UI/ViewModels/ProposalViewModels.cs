using System.ComponentModel.DataAnnotations;

namespace GCAIMP_UI.ViewModels;

/// <summary>Component 3 (P-a): a new modification proposal. The procedure is the final check.</summary>
public class SubmitProposalVm
{
    public static readonly string[] Types = { "Content Update", "Semester Change", "Course Addition", "Prerequisite Change" };

    [Required(ErrorMessage = "Enter a title for the proposal."), StringLength(150, ErrorMessage = "The title can be at most 150 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Choose a modification type.")]
    [Display(Name = "Modification type")]
    public string? ModificationType { get; set; }

    [Required(ErrorMessage = "Choose a program.")]
    [Display(Name = "Program")]
    public int? ProgramId { get; set; }

    /// <summary>"VersionLabel|AcademicYear" of the chosen curriculum version.</summary>
    [Required(ErrorMessage = "Choose a curriculum version.")]
    [Display(Name = "Curriculum version")]
    public string? VersionKey { get; set; }

    [Display(Name = "Course (optional)")]
    public string? CourseCode { get; set; }

    [Display(Name = "Assessment that missed its target (optional)")]
    public int? AssessmentId { get; set; }

    [StringLength(1000, ErrorMessage = "The rationale can be at most 1000 characters.")]
    public string? Rationale { get; set; }

    [StringLength(1000, ErrorMessage = "The current state can be at most 1000 characters.")]
    [Display(Name = "Current state")]
    public string? CurrentStateSummary { get; set; }

    [StringLength(1000, ErrorMessage = "The proposed state can be at most 1000 characters.")]
    [Display(Name = "Proposed state")]
    public string? ProposedStateSummary { get; set; }
}

/// <summary>Component 3 (P-c): revise a proposal that was returned for revision.</summary>
public class ReviseProposalVm
{
    public int ProposalId { get; set; }

    [StringLength(1000, ErrorMessage = "The rationale can be at most 1000 characters.")]
    public string? Rationale { get; set; }

    [StringLength(1000, ErrorMessage = "The proposed state can be at most 1000 characters.")]
    [Display(Name = "Proposed state")]
    public string? ProposedStateSummary { get; set; }

    // Shown only
    public string Title { get; set; } = "";
    public string? ReturnComments { get; set; }
    public string? ReturnedBy { get; set; }
}

/// <summary>A Reviewer, Dean or University decision. Comments are required unless the decision is Approved.</summary>
public class DecisionVm : IValidatableObject
{
    public static readonly string[] Decisions = { "Approved", "Rejected", "Returned for Revision" };

    public int ItemId { get; set; }

    [Required(ErrorMessage = "Choose a decision.")]
    public string? Decision { get; set; }

    [StringLength(1000, ErrorMessage = "Comments can be at most 1000 characters.")]
    public string? Comments { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Decision != null && !Decisions.Contains(Decision))
            yield return new ValidationResult("Choose Approved, Rejected or Returned for Revision.", new[] { nameof(Decision) });
        if (Decision is "Rejected" or "Returned for Revision" && string.IsNullOrWhiteSpace(Comments))
            yield return new ValidationResult("Comments are required when you reject or return. Explain the reason or what must change.", new[] { nameof(Comments) });
    }
}

/// <summary>One row of an approval history.</summary>
public record HistoryRow(int ApprovalId, string Decision, string Level, string Approver, DateOnly Date, string? Comments);

/// <summary>A proposal with its details and history, for the history and decision pages.</summary>
public class ProposalDetailsVm
{
    public int ProposalId { get; set; }
    public int ProposerId { get; set; }
    public string Title { get; set; } = "";
    public string? ModificationType { get; set; }
    public string? Rationale { get; set; }
    public string? CurrentStateSummary { get; set; }
    public string? ProposedStateSummary { get; set; }
    public DateOnly SubmissionDate { get; set; }
    public string Proposer { get; set; } = "";
    public string? Program { get; set; }
    public string? Version { get; set; }
    public string? CourseCode { get; set; }
    public int? AssessmentId { get; set; }
    public string Status { get; set; } = "";
    public bool CanRevise { get; set; }
    public List<HistoryRow> History { get; set; } = new();
}

/// <summary>A-c: a program of the dean's faculty with its active version and its draft versions.</summary>
public class ProgramVersionsVm
{
    public int ProgramId { get; set; }
    public string ProgramName { get; set; } = "";
    public string? Active { get; set; }
    public List<DraftVersionVm> Drafts { get; set; } = new();
}

public record DraftVersionVm(string VersionLabel, string AcademicYear, string? EffectivePeriod, int CourseCount);

/// <summary>A-d: an escalated initiative and its approval history.</summary>
public class InitiativeDetailsVm
{
    public int InitiativeId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? Motivation { get; set; }
    public string Status { get; set; } = "";
    public string Course { get; set; } = "";
    public string Faculty { get; set; } = "";
    public string Submitter { get; set; } = "";
    public DateOnly RegistrationDate { get; set; }
    public DateOnly? Deadline { get; set; }
    public List<HistoryRow> History { get; set; } = new();
}

/// <summary>A row of "My proposals".</summary>
public record ProposalListRow(int ProposalId, string Title, string? Program, DateOnly SubmissionDate, string Status);

/// <summary>Works out a proposal's workflow status from its latest approval record.</summary>
public static class ProposalStatus
{
    public const string Returned = "Returned for revision";
    public const string Revised = "Revised – awaiting review";

    /// <summary>D10: the proposer may revise (again) until a reviewer decides again.</summary>
    public static bool IsRevisable(string status) => status is Returned or Revised;

    public static string Compute(string? decision, string? level, int? latestId, int? revisedFor) => (decision, level) switch
    {
        (null, _) => "Awaiting review",
        ("Returned for Revision", _) => revisedFor == latestId ? Revised : Returned,
        ("Approved", "Reviewer") => "Awaiting Dean",
        ("Rejected", "Reviewer") => "Rejected by reviewer",
        ("Approved", _) => "Approved",
        ("Rejected", _) => "Rejected",
        _ => decision!,
    };

    /// <summary>Theme pill class (site.css) for a status: "pill pill-ok" etc.</summary>
    public static string Badge(string status) => "pill " + status switch
    {
        "Approved" => "pill-ok",
        "Rejected" or "Rejected by reviewer" => "pill-bad",
        Returned => "pill-warn",
        Revised or "Awaiting Dean" => "pill-info",
        _ => "pill-wait",
    };
}
