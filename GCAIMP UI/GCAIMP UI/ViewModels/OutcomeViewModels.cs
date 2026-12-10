using System.ComponentModel.DataAnnotations;

namespace GCAIMP_UI.ViewModels;

// ---------- Component 2: Learning Outcomes (instructors) ----------

/// <summary>Add ILO (LO-a) and Edit ILO (C2-13). On Edit the code is shown but not changed.</summary>
public class IloVm
{
    public string CourseCode { get; set; } = "";

    [Required(ErrorMessage = "Enter the ILO code, for example ILO2.")]
    [StringLength(20, ErrorMessage = "ILO code can be at most 20 characters.")]
    [Display(Name = "ILO code")]
    public string IloCode { get; set; } = "";

    [Required(ErrorMessage = "Enter the statement: what students will be able to do.")]
    [StringLength(1000, ErrorMessage = "Statement can be at most 1000 characters.")]
    [Display(Name = "Statement")]
    public string Statement { get; set; } = "";

    [Required(ErrorMessage = "Choose a cognitive level: Remember, Understand, Apply, Analyze, Evaluate or Create.")]
    [Display(Name = "Cognitive level")]
    public string? CognitiveLevel { get; set; }
}

/// <summary>Map an ILO to a PLO (LO-b). Plo is "programId|PLOcode".</summary>
public class MapIloVm
{
    public string CourseCode { get; set; } = "";
    public string IloCode { get; set; } = "";

    [Required(ErrorMessage = "Choose the program learning outcome (PLO) this ILO contributes to.")]
    [Display(Name = "Program learning outcome")]
    public string? Plo { get; set; }

    [Required(ErrorMessage = "Choose the coverage level: Introduced, Reinforced or Mastered.")]
    [Display(Name = "Coverage level")]
    public string? CoverageLevel { get; set; }

    [Required(ErrorMessage = "Say whether this ILO is an assessment point for the PLO: choose Yes or No.")]
    [Display(Name = "Assessment point")]
    public string? AssessmentPoint { get; set; }
}

/// <summary>Numbers arrive as text and are checked by the controller, so "70,5", "1e2" or "abc" get a clear message.</summary>
public class RecordAssessmentVm
{
    public string CourseCode { get; set; } = "";
    public int SemesterId { get; set; }
    public string SectionId { get; set; } = "";

    [Required(ErrorMessage = "Choose the ILO you assessed.")]
    [Display(Name = "ILO")]
    public string? IloCode { get; set; }

    [Required(ErrorMessage = "Choose the mapping (PLO) this assessment counts towards.")]
    [Display(Name = "Mapping")]
    public int? MappingId { get; set; }

    [Required(ErrorMessage = "Enter the instrument, for example Final Exam Q3.")]
    [StringLength(150, ErrorMessage = "Instrument can be at most 150 characters.")]
    public string Instrument { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Enter the target threshold, a number from 0 to 100.")]
    [Display(Name = "Target threshold (%)")]
    public string? TargetThreshold { get; set; }

    [Required(ErrorMessage = "Enter the attained value, a number from 0 to 100.")]
    [Display(Name = "Attained value (%)")]
    public string? AttainedValue { get; set; }

    [Display(Name = "Sample size")]
    public string? SampleSize { get; set; }

    [StringLength(1000, ErrorMessage = "Analysis notes can be at most 1000 characters.")]
    [Display(Name = "Analysis notes")]
    public string? AnalysisNotes { get; set; }
}

/// <summary>Add or edit the corrective action of an unmet assessment (AS-b).</summary>
public class CorrectiveActionVm
{
    public int AssessmentId { get; set; }

    [Required(ErrorMessage = "Enter the corrective action: what you will change so students reach the target.")]
    [StringLength(1000, ErrorMessage = "Corrective action can be at most 1000 characters.")]
    [Display(Name = "Corrective action")]
    public string CorrectiveAction { get; set; } = "";
}

/// <summary>One course on My courses.</summary>
public record MyCourseRow(string CourseCode, string Title, string TypeLabel, int IloCount, int MappingCount, List<string> Terms);

/// <summary>One mapping on My mappings / a course page.</summary>
public record MappingRow(int MappingId, string CourseCode, string IloCode, string ProgramName, string PloCode,
    string CoverageLevel, bool IsAssessmentPoint, string Status);

/// <summary>One PLO's attainment in a semester (AS-c). Rate is null when there are no assessments.</summary>
public record AttainmentRow(string PloCode, string Statement, string? Category, decimal? Rate)
{
    /// <summary>66.67%, 50%, 100%.</summary>
    public string RateText => Rate is decimal r ? r.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%" : "No assessments";
}

public static class Pct
{
    /// <summary>70, 72.5, 70.25 (no trailing zeros).</summary>
    public static string Of(decimal d) => d.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>One assessment of an offering (ViewOfferingAssessments plus the mapping and sample size).</summary>
public record AssessmentRow(int AssessmentId, string IloCode, string Instrument, decimal Target, decimal Attained, bool Met,
    int MappingId, string PloCode, int? SampleSize, string? CorrectiveAction);

/// <summary>One unmet assessment (ViewUnmetAssessments plus the instrument).</summary>
public record UnmetRow(int AssessmentId, string CourseCode, string IloCode, string IloStatement, string SemesterLabel, DateOnly SemesterStart,
    string SectionId, string Instrument, decimal Target, decimal Attained, string? CorrectiveAction);

/// <summary>One semester of TrackCorrectiveActionEffect.</summary>
public record TrendRow(string SemesterLabel, DateOnly Start, decimal Target, decimal Attained, bool Met, string? CorrectiveAction);

// ---------- Component 2: curriculum reviewers ----------

public record PloInfo(string Code, string Statement, string? Category);

/// <summary>One approved mapping on the curriculum map.</summary>
public record MapEntry(string PloCode, string CourseCode, string CourseTitle, string IloCode, string IloStatement, string Level, bool IsAssessmentPoint);

/// <summary>One line of the coverage summary: a PLO at a coverage level.</summary>
public record CoverageLine(string PloCode, string Level, int Courses, int AssessmentPoints);

public class CurriculumMapVm
{
    public GCAIMP_UI.Models.Program? Program { get; init; }
    public List<PloInfo> Plos { get; init; } = new();
    public List<MapEntry> Entries { get; init; } = new();
    public List<CoverageLine> Coverage { get; init; } = new();

    /// <summary>Matrix rows: the courses that have at least one approved mapping.</summary>
    public List<(string Code, string Title)> Courses =>
        Entries.Select(e => (e.CourseCode, e.CourseTitle)).Distinct().OrderBy(c => c.CourseCode).ToList();

    /// <summary>The entries of one matrix cell.</summary>
    public List<MapEntry> Cell(string course, string plo) =>
        Entries.Where(e => e.CourseCode == course && e.PloCode == plo).ToList();
}
