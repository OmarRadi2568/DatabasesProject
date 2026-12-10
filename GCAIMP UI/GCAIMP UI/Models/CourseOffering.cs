using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class CourseOffering
{
    public string CourseCode { get; set; } = null!;

    public int SemesterId { get; set; }

    public string SectionId { get; set; } = null!;

    public string? DeliveryMode { get; set; }

    public int EnrolledCount { get; set; }

    public string OfferingStatus { get; set; } = null!;

    public int InstructorId { get; set; }

    public virtual Course CourseCodeNavigation { get; set; } = null!;

    public virtual ICollection<InnovationInitiative> InnovationInitiatives { get; set; } = new List<InnovationInitiative>();

    public virtual AcademicInstructor Instructor { get; set; } = null!;

    public virtual ICollection<OutcomeAssessment> OutcomeAssessments { get; set; } = new List<OutcomeAssessment>();

    public virtual Semester Semester { get; set; } = null!;

    public virtual ICollection<TeachingAssistant> Ta { get; set; } = new List<TeachingAssistant>();
}
