using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class TeachingAssistant
{
    public int MemberId { get; set; }

    public string? AssistantLevel { get; set; }

    public int SupervisorId { get; set; }

    public virtual AcademicMember Member { get; set; } = null!;

    public virtual AcademicInstructor Supervisor { get; set; } = null!;

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();
}
