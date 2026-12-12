using System.ComponentModel.DataAnnotations;

namespace GCAIMP_UI.ViewModels;

public class LoginVm
{
    [Required(ErrorMessage = "Enter your e-mail.")]
    [EmailAddress(ErrorMessage = "Enter a valid e-mail such as name@giu-demo.edu.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public class RegisterAdminVm
{
    [Required(ErrorMessage = "Enter your full name."), StringLength(150, ErrorMessage = "Name can be at most 150 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter your university ID."), StringLength(50, ErrorMessage = "University ID can be at most 50 characters.")]
    [Display(Name = "University ID")]
    public string UniversityIdNo { get; set; } = "";

    [Required(ErrorMessage = "Enter your e-mail."), StringLength(150, ErrorMessage = "E-mail can be at most 150 characters.")]
    [EmailAddress(ErrorMessage = "Enter a valid e-mail such as name@giu-demo.edu.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter a phone number.")]
    [StringLength(50, ErrorMessage = "Phone can be at most 50 characters.")]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Display(Name = "Academic rank")]
    public string? AcademicRank { get; set; }

    [StringLength(50)]
    [Display(Name = "Employment status")]
    public string? EmploymentStatus { get; set; }

    [Required(ErrorMessage = "Choose a faculty.")]
    [Display(Name = "Faculty")]
    public int? FacultyId { get; set; }

    [Required(ErrorMessage = "Choose a password."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Repeat the password."), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The two passwords do not match. Type the same password in both boxes.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";

    // Needed only for the very first System Admin; checked in the controller.
    [StringLength(200), DataType(DataType.Password)]
    [Display(Name = "Setup code")]
    public string? SetupCode { get; set; }
}

public class AddMemberVm
{
    [Required(ErrorMessage = "Enter the full name."), StringLength(150, ErrorMessage = "Name can be at most 150 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter the university ID."), StringLength(50, ErrorMessage = "University ID can be at most 50 characters.")]
    [Display(Name = "University ID")]
    public string UniversityIdNo { get; set; } = "";

    [Required(ErrorMessage = "Enter the e-mail."), StringLength(150, ErrorMessage = "E-mail can be at most 150 characters.")]
    [EmailAddress(ErrorMessage = "Enter a valid e-mail such as name@giu-demo.edu.")]
    public string Email { get; set; } = "";

    [StringLength(50, ErrorMessage = "Phone can be at most 50 characters.")]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Display(Name = "Academic rank")]
    public string? AcademicRank { get; set; }

    [StringLength(50)]
    [Display(Name = "Employment status")]
    public string? EmploymentStatus { get; set; }

    [Required(ErrorMessage = "Choose the account status.")]
    [Display(Name = "Account status")]
    public string AccountStatus { get; set; } = "Active";

    [Required(ErrorMessage = "Choose a faculty.")]
    [Display(Name = "Faculty")]
    public int? FacultyId { get; set; }
}

public class ChangePasswordVm
{
    [Required(ErrorMessage = "Enter your current password."), DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Choose a new password."), DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Repeat the new password."), DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "The two passwords do not match. Type the same password in both boxes.")]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = "";
}

public class AssignInstructorVm
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";

    [Required(ErrorMessage = "Enter the research area, for example Machine Learning.")]
    [StringLength(150, ErrorMessage = "Research area can be at most 150 characters.")]
    [Display(Name = "Research area")]
    public string? ResearchArea { get; set; }

    [Required(ErrorMessage = "Enter the office location, for example B2.14.")]
    [StringLength(50, ErrorMessage = "Office location can be at most 50 characters.")]
    [Display(Name = "Office location")]
    public string? OfficeLocation { get; set; }

    [Required(ErrorMessage = "Enter the teaching load (0 or more).")]
    [Range(0, int.MaxValue, ErrorMessage = "Teaching load must be a whole number of 0 or more.")]
    [Display(Name = "Teaching load")]
    public int? TeachingLoad { get; set; }
}

public class AssignTaVm
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";

    [StringLength(50, ErrorMessage = "Assistant level can be at most 50 characters.")]
    [Display(Name = "Assistant level")]
    public string? AssistantLevel { get; set; }

    [Required(ErrorMessage = "Choose a supervising instructor.")]
    [Display(Name = "Supervisor")]
    public int? SupervisorId { get; set; }
}
