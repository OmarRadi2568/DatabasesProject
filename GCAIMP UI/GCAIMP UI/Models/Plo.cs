using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class Plo
{
    public int ProgramId { get; set; }

    public string Plocode { get; set; } = null!;

    public string Plostatement { get; set; } = null!;

    public string? Category { get; set; }

    public virtual ICollection<OutcomeMapping> OutcomeMappings { get; set; } = new List<OutcomeMapping>();

    public virtual Program Program { get; set; } = null!;
}
