using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Faculty
{
    public int FacultyId { get; set; }

    public string FacultyName { get; set; } = null!;

    public string? FacultyDescription { get; set; }

    public DateOnly? EstablishmentDate { get; set; }

    public int? DeanId { get; set; }

    public virtual ICollection<AcademicMember> AcademicMembers { get; set; } = new List<AcademicMember>();

    public virtual Dean? Dean { get; set; }

    public virtual ICollection<InnovationInitiative> InnovationInitiatives { get; set; } = new List<InnovationInitiative>();

    public virtual ICollection<Program> Programs { get; set; } = new List<Program>();
}
