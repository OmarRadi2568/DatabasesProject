using System;
using System.Collections.Generic;

namespace GCAIMP_UI.Models;

public partial class OutcomeAssessment
{
    public int AssessmentId { get; set; }

    public string Instrument { get; set; } = null!;

    public string? AssessmentDescription { get; set; }

    public decimal TargetThreshold { get; set; }

    public decimal AttainedValue { get; set; }

    public int? SampleSize { get; set; }

    public bool? TargetMet { get; set; }

    public string? AnalysisNotes { get; set; }

    public string? CorrectiveAction { get; set; }

    public string CourseCode { get; set; } = null!;

    public string Ilocode { get; set; } = null!;

    public int SemesterId { get; set; }

    public string SectionId { get; set; } = null!;

    public int MappingId { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual CourseOffering CourseOffering { get; set; } = null!;

    public virtual Ilo Ilo { get; set; } = null!;

    public virtual ICollection<InnovationInitiative> InnovationInitiatives { get; set; } = new List<InnovationInitiative>();

    public virtual OutcomeMapping Mapping { get; set; } = null!;

    public virtual ICollection<ModificationProposal> ModificationProposals { get; set; } = new List<ModificationProposal>();

    public virtual ICollection<AccreditationReview> Reviews { get; set; } = new List<AccreditationReview>();
}
