using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AcademicMember
{
    public int MemberId { get; set; }

    public string FullName { get; set; } = null!;

    public string UniversityIdno { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string? AcademicRank { get; set; }

    public string? EmploymentStatus { get; set; }

    public string AccountStatus { get; set; } = null!;

    public int FacultyId { get; set; }

    public string? PasswordHash { get; set; }

    public bool MustChangePassword { get; set; }

    public bool IsSystemAdmin { get; set; }

    public string? ProfilePicturePath { get; set; }

    public virtual AcademicInstructor? AcademicInstructor { get; set; }

    public virtual ICollection<ApprovalRecord> ApprovalRecords { get; set; } = new List<ApprovalRecord>();

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual CurriculumReviewer? CurriculumReviewer { get; set; }

    public virtual Dean? Dean { get; set; }

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<InitiativeMember> InitiativeMembers { get; set; } = new List<InitiativeMember>();

    public virtual ICollection<InnovationInitiative> InnovationInitiatives { get; set; } = new List<InnovationInitiative>();

    public virtual ICollection<MemberAccessScope> MemberAccessScopes { get; set; } = new List<MemberAccessScope>();

    public virtual ICollection<NotificationRecipient> NotificationRecipients { get; set; } = new List<NotificationRecipient>();

    public virtual TeachingAssistant? TeachingAssistant { get; set; }

    public virtual UniversityManagement? UniversityManagement { get; set; }

    public virtual ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
}
