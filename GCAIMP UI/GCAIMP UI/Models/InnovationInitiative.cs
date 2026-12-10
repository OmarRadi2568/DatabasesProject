using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class InnovationInitiative
{
    public int InitiativeId { get; set; }

    public string Title { get; set; } = null!;

    public string? InitiativeDescription { get; set; }

    public string? Motivation { get; set; }

    public DateOnly RegistrationDate { get; set; }

    public DateOnly? ImplementationDeadline { get; set; }

    public string InitiativeStatus { get; set; } = null!;

    public string CourseCode { get; set; } = null!;

    public int SemesterId { get; set; }

    public string SectionId { get; set; } = null!;

    public int FacultyId { get; set; }

    public int SubmitterId { get; set; }

    public int? TargetStartSemesterId { get; set; }

    public int? AssessmentId { get; set; }

    public virtual AiToolIntegration? AiToolIntegration { get; set; }

    public virtual ICollection<ApprovalRecord> ApprovalRecords { get; set; } = new List<ApprovalRecord>();

    public virtual OutcomeAssessment? Assessment { get; set; }

    public virtual AssessmentRedesign? AssessmentRedesign { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual CourseOffering CourseOffering { get; set; } = null!;

    public virtual ICollection<Evidence> Evidences { get; set; } = new List<Evidence>();

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<InitiativeMember> InitiativeMembers { get; set; } = new List<InitiativeMember>();

    public virtual MethodologyChange? MethodologyChange { get; set; }

    public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

    public virtual ICollection<OutcomeReport> OutcomeReports { get; set; } = new List<OutcomeReport>();

    public virtual ICollection<StudentFeedback> StudentFeedbacks { get; set; } = new List<StudentFeedback>();

    public virtual AcademicMember Submitter { get; set; } = null!;

    public virtual Semester? TargetStartSemester { get; set; }

    public virtual ICollection<TrainingRequirement> TrainingRequirements { get; set; } = new List<TrainingRequirement>();

    public virtual ICollection<Tool> Tools { get; set; } = new List<Tool>();
}
