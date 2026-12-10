using System.ComponentModel.DataAnnotations;

namespace GCAIMP_UI.ViewModels;

// ---------- Component 1: Academic Structure ----------

public class AddProgramVm
{
    public static readonly string[] DegreeLevels = { "Bachelor", "Master", "PhD", "Diploma" };

    [Required(ErrorMessage = "Enter the program name."), StringLength(150, ErrorMessage = "Program name can be at most 150 characters.")]
    [Display(Name = "Program name")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Choose the faculty the program belongs to.")]
    [Display(Name = "Faculty")]
    public int? FacultyId { get; set; }

    [Display(Name = "Degree level")]
    public string? DegreeLevel { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Total credit hours must be a whole number greater than 0, or left empty.")]
    [Display(Name = "Total credit hours")]
    public int? TotalCreditHours { get; set; }

    [StringLength(50, ErrorMessage = "Standard duration can be at most 50 characters.")]
    [Display(Name = "Standard duration")]
    public string? StandardDuration { get; set; }

    [StringLength(1000, ErrorMessage = "Description can be at most 1000 characters.")]
    public string? Description { get; set; }
}

public class AddCourseVm
{
    public static readonly string[] Types = { "Core", "Elective" };

    [Required(ErrorMessage = "Enter the course code, for example CSEN330."), StringLength(20, ErrorMessage = "Course code can be at most 20 characters.")]
    [Display(Name = "Course code")]
    public string CourseCode { get; set; } = "";

    [Required(ErrorMessage = "Enter the course title."), StringLength(150, ErrorMessage = "Title can be at most 150 characters.")]
    public string Title { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Enter the credit hours (a whole number greater than 0).")]
    [Range(1, int.MaxValue, ErrorMessage = "Credit hours must be a whole number greater than 0.")]
    [Display(Name = "Credit hours")]
    public int? CreditHours { get; set; }

    [StringLength(50, ErrorMessage = "Level can be at most 50 characters.")]
    public string? Level { get; set; }

    [Required(ErrorMessage = "Choose whether the course is Core or Elective.")]
    [Display(Name = "Course type")]
    public string? CourseType { get; set; }

    // Core only
    [Range(1, int.MaxValue, ErrorMessage = "Default study semester must be a whole number greater than 0, or left empty.")]
    [Display(Name = "Default study semester")]
    public int? DefaultStudySemester { get; set; }

    [StringLength(150, ErrorMessage = "Program name can be at most 150 characters.")]
    [Display(Name = "Required for program")]
    public string? RequiredForProgram { get; set; }

    // Elective only
    [StringLength(150, ErrorMessage = "Elective pool can be at most 150 characters.")]
    [Display(Name = "Elective pool")]
    public string? ElectivePool { get; set; }

    [StringLength(150, ErrorMessage = "Minimum selection rule can be at most 150 characters.")]
    [Display(Name = "Minimum selection rule")]
    public string? MinSelectionRule { get; set; }
}

// ---------- Component 1: Course Offerings ----------

public class CreateOfferingVm
{
    public static readonly string[] DeliveryModes = { "In-person", "Online", "Hybrid" };

    [Required(ErrorMessage = "Choose the course to offer.")]
    [Display(Name = "Course")]
    public string? CourseCode { get; set; }

    [Required(ErrorMessage = "Choose the semester.")]
    [Display(Name = "Semester")]
    public int? SemesterId { get; set; }

    [Required(ErrorMessage = "Enter the section, for example S1."), StringLength(20, ErrorMessage = "Section can be at most 20 characters.")]
    [Display(Name = "Section")]
    public string SectionId { get; set; } = "";

    [Required(ErrorMessage = "Choose the delivery mode: In-person, Online or Hybrid.")]
    [Display(Name = "Delivery mode")]
    public string? DeliveryMode { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Enrolled count must be a whole number, 0 or more.")]
    [Display(Name = "Enrolled students")]
    public int? EnrolledCount { get; set; } = 0;

    [Required(ErrorMessage = "Choose the instructor who teaches this offering.")]
    [Display(Name = "Instructor")]
    public int? InstructorId { get; set; }
}

public class AssignOfferingTaVm
{
    public string CourseCode { get; set; } = "";
    public int SemesterId { get; set; }
    public string SectionId { get; set; } = "";

    [Required(ErrorMessage = "Choose the teaching assistant to assign.")]
    [Display(Name = "Teaching assistant")]
    public int? TaId { get; set; }
}

/// <summary>One offering on the admin Offerings page and the Assign TA page.</summary>
public record OfferingRow(
    string CourseCode, string CourseTitle, int SemesterId, string SectionId, string? DeliveryMode,
    int EnrolledCount, string OfferingStatus, int InstructorId, string InstructorName, List<string> TaNames);

public record SemesterOption(int Id, string Label, bool Ended, bool Current);
