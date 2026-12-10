using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class AcademicInstructor
{
    public int MemberId { get; set; }

    public string? ResearchArea { get; set; }

    public string? OfficeLocation { get; set; }

    public int? TeachingLoad { get; set; }

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual AcademicMember Member { get; set; } = null!;

    public virtual ICollection<ModificationProposal> ModificationProposals { get; set; } = new List<ModificationProposal>();

    public virtual ICollection<TeachingAssistant> TeachingAssistants { get; set; } = new List<TeachingAssistant>();
}
