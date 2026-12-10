using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Semester
{
    public int SemesterId { get; set; }

    public string SemesterName { get; set; } = null!;

    public string AcademicYear { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual ICollection<InnovationInitiative> InnovationInitiatives { get; set; } = new List<InnovationInitiative>();

    public virtual ICollection<OutcomeReport> OutcomeReports { get; set; } = new List<OutcomeReport>();

    public virtual ICollection<StudentFeedback> StudentFeedbacks { get; set; } = new List<StudentFeedback>();

    public virtual ICollection<Dean> Deans { get; set; } = new List<Dean>();
}
