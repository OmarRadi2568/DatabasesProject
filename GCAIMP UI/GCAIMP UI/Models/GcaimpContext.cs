using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GCAIMP_UI.Models;

public partial class GcaimpContext : DbContext
{
    public GcaimpContext()
    {
    }

    public GcaimpContext(DbContextOptions<GcaimpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcademicInstructor> AcademicInstructors { get; set; }

    public virtual DbSet<AcademicMember> AcademicMembers { get; set; }

    public virtual DbSet<AccreditationReview> AccreditationReviews { get; set; }

    public virtual DbSet<AiTool> AiTools { get; set; }

    public virtual DbSet<AiToolIntegration> AiToolIntegrations { get; set; }

    public virtual DbSet<ApprovalRecord> ApprovalRecords { get; set; }

    public virtual DbSet<AssessmentRedesign> AssessmentRedesigns { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<CoreCourse> CoreCourses { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseOffering> CourseOfferings { get; set; }

    public virtual DbSet<CourseRequisite> CourseRequisites { get; set; }

    public virtual DbSet<CurriculumReviewer> CurriculumReviewers { get; set; }

    public virtual DbSet<CurriculumVersion> CurriculumVersions { get; set; }

    public virtual DbSet<Dean> Deans { get; set; }

    public virtual DbSet<ElectiveCourse> ElectiveCourses { get; set; }

    public virtual DbSet<Evidence> Evidences { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Ilo> Ilos { get; set; }

    public virtual DbSet<InPersonTraining> InPersonTrainings { get; set; }

    public virtual DbSet<InitiativeMember> InitiativeMembers { get; set; }

    public virtual DbSet<InnovationInitiative> InnovationInitiatives { get; set; }

    public virtual DbSet<MemberAccessScope> MemberAccessScopes { get; set; }

    public virtual DbSet<MethodologyChange> MethodologyChanges { get; set; }

    public virtual DbSet<Milestone> Milestones { get; set; }

    public virtual DbSet<ModificationProposal> ModificationProposals { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationRecipient> NotificationRecipients { get; set; }

    public virtual DbSet<OnlineTraining> OnlineTrainings { get; set; }

    public virtual DbSet<OutcomeAssessment> OutcomeAssessments { get; set; }

    public virtual DbSet<OutcomeMapping> OutcomeMappings { get; set; }

    public virtual DbSet<OutcomeReport> OutcomeReports { get; set; }

    public virtual DbSet<Plo> Plos { get; set; }

    public virtual DbSet<Program> Programs { get; set; }

    public virtual DbSet<ReviewerCommittee> ReviewerCommittees { get; set; }

    public virtual DbSet<Semester> Semesters { get; set; }

    public virtual DbSet<StudentFeedback> StudentFeedbacks { get; set; }

    public virtual DbSet<TeachingAssistant> TeachingAssistants { get; set; }

    public virtual DbSet<TeachingMethodology> TeachingMethodologies { get; set; }

    public virtual DbSet<Tool> Tools { get; set; }

    public virtual DbSet<TrainingRequirement> TrainingRequirements { get; set; }

    public virtual DbSet<TrainingSession> TrainingSessions { get; set; }

    public virtual DbSet<UniversityManagement> UniversityManagements { get; set; }

    public virtual DbSet<VersionCourse> VersionCourses { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicInstructor>(entity =>
        {
            entity.HasKey(e => e.MemberId);

            entity.ToTable("Academic_Instructor");

            entity.Property(e => e.MemberId)
                .ValueGeneratedNever()
                .HasColumnName("MemberID");
            entity.Property(e => e.OfficeLocation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ResearchArea)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithOne(p => p.AcademicInstructor)
                .HasForeignKey<AcademicInstructor>(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instructor_Member");
        });

        modelBuilder.Entity<AcademicMember>(entity =>
        {
            entity.HasKey(e => e.MemberId);

            entity.ToTable("Academic_Member");

            entity.HasIndex(e => e.Email, "UQ_Member_Email").IsUnique();

            entity.HasIndex(e => e.UniversityIdno, "UQ_Member_UniID").IsUnique();

            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.AcademicRank)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AccountStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Active", "DF_Member_AccountStatus");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EmploymentStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FacultyId).HasColumnName("FacultyID");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UniversityIdno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UniversityIDNo");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MustChangePassword).HasDefaultValue(false, "DF_Member_MustChange");
            entity.Property(e => e.IsSystemAdmin).HasDefaultValue(false, "DF_Member_IsAdmin");
            entity.Property(e => e.ProfilePicturePath)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.Faculty).WithMany(p => p.AcademicMembers)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Member_Faculty");
        });

        modelBuilder.Entity<AccreditationReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId);

            entity.ToTable("Accreditation_Review");

            entity.Property(e => e.ReviewId).HasColumnName("ReviewID");
            entity.Property(e => e.AccreditingBody)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Decision)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.ReviewCycle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReviewStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Open", "DF_AccR_Status");
            entity.Property(e => e.ReviewType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Program).WithMany(p => p.AccreditationReviews)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccR_Program");

            entity.HasMany(d => d.Assessments).WithMany(p => p.Reviews)
                .UsingEntity<Dictionary<string, object>>(
                    "ReviewAssessment",
                    r => r.HasOne<OutcomeAssessment>().WithMany()
                        .HasForeignKey("AssessmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RA_Assessment"),
                    l => l.HasOne<AccreditationReview>().WithMany()
                        .HasForeignKey("ReviewId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RA_Review"),
                    j =>
                    {
                        j.HasKey("ReviewId", "AssessmentId");
                        j.ToTable("Review_Assessment");
                        j.IndexerProperty<int>("ReviewId").HasColumnName("ReviewID");
                        j.IndexerProperty<int>("AssessmentId").HasColumnName("AssessmentID");
                    });

            entity.HasMany(d => d.Evidences).WithMany(p => p.Reviews)
                .UsingEntity<Dictionary<string, object>>(
                    "ReviewEvidence",
                    r => r.HasOne<Evidence>().WithMany()
                        .HasForeignKey("EvidenceId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RE_Evidence"),
                    l => l.HasOne<AccreditationReview>().WithMany()
                        .HasForeignKey("ReviewId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RE_Review"),
                    j =>
                    {
                        j.HasKey("ReviewId", "EvidenceId");
                        j.ToTable("Review_Evidence");
                        j.IndexerProperty<int>("ReviewId").HasColumnName("ReviewID");
                        j.IndexerProperty<int>("EvidenceId").HasColumnName("EvidenceID");
                    });

            entity.HasMany(d => d.Mappings).WithMany(p => p.Reviews)
                .UsingEntity<Dictionary<string, object>>(
                    "ReviewMapping",
                    r => r.HasOne<OutcomeMapping>().WithMany()
                        .HasForeignKey("MappingId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RM_Mapping"),
                    l => l.HasOne<AccreditationReview>().WithMany()
                        .HasForeignKey("ReviewId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RM_Review"),
                    j =>
                    {
                        j.HasKey("ReviewId", "MappingId");
                        j.ToTable("Review_Mapping");
                        j.IndexerProperty<int>("ReviewId").HasColumnName("ReviewID");
                        j.IndexerProperty<int>("MappingId").HasColumnName("MappingID");
                    });
        });

        modelBuilder.Entity<AiTool>(entity =>
        {
            entity.HasKey(e => e.ToolId);

            entity.ToTable("AI_Tool");

            entity.Property(e => e.ToolId)
                .ValueGeneratedNever()
                .HasColumnName("ToolID");
            entity.Property(e => e.CostModel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.HostingMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LicenseType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModelVersion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ToolProvider)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Tool).WithOne(p => p.AiTool)
                .HasForeignKey<AiTool>(d => d.ToolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AITool_Tool");
        });

        modelBuilder.Entity<AiToolIntegration>(entity =>
        {
            entity.HasKey(e => e.InitiativeId);

            entity.ToTable("AI_Tool_Integration");

            entity.Property(e => e.InitiativeId)
                .ValueGeneratedNever()
                .HasColumnName("InitiativeID");
            entity.Property(e => e.AcademicIntegrityNotes)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.DataPrivacyNotes)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.IntegrationObjective)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ToolCategory)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Initiative).WithOne(p => p.AiToolIntegration)
                .HasForeignKey<AiToolIntegration>(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ATI_Initiative");
        });

        modelBuilder.Entity<ApprovalRecord>(entity =>
        {
            entity.HasKey(e => e.ApprovalId);

            entity.ToTable("Approval_Record");

            entity.Property(e => e.ApprovalId).HasColumnName("ApprovalID");
            entity.Property(e => e.Comments)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.DeciderId).HasColumnName("DeciderID");
            entity.Property(e => e.Decision)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DecisionDate).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_AP_Date");
            entity.Property(e => e.DecisionLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.ProposalId).HasColumnName("ProposalID");

            entity.HasOne(d => d.Decider).WithMany(p => p.ApprovalRecords)
                .HasForeignKey(d => d.DeciderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AP_Decider");

            entity.HasOne(d => d.Initiative).WithMany(p => p.ApprovalRecords)
                .HasForeignKey(d => d.InitiativeId)
                .HasConstraintName("FK_AP_Initiative");

            entity.HasOne(d => d.Proposal).WithMany(p => p.ApprovalRecords)
                .HasForeignKey(d => d.ProposalId)
                .HasConstraintName("FK_AP_Proposal");
        });

        modelBuilder.Entity<AssessmentRedesign>(entity =>
        {
            entity.HasKey(e => e.InitiativeId);

            entity.ToTable("Assessment_Redesign");

            entity.Property(e => e.InitiativeId)
                .ValueGeneratedNever()
                .HasColumnName("InitiativeID");
            entity.Property(e => e.AssessmentTypeAffected)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FairnessSafeguards)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.RubricWeightingChanges)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.Initiative).WithOne(p => p.AssessmentRedesign)
                .HasForeignKey<AssessmentRedesign>(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AR_Initiative");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.ToTable("Audit_Log");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.ActionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ActorId).HasColumnName("ActorID");
            entity.Property(e => e.ApprovalId).HasColumnName("ApprovalID");
            entity.Property(e => e.AssessmentId).HasColumnName("AssessmentID");
            entity.Property(e => e.ChangeSummary)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.EvidenceId).HasColumnName("EvidenceID");
            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.LoggedAt)
                .HasDefaultValueSql("(getdate())", "DF_AL_LoggedAt")
                .HasColumnType("datetime");
            entity.Property(e => e.ProposalId).HasColumnName("ProposalID");

            entity.HasOne(d => d.Actor).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.ActorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AL_Actor");

            entity.HasOne(d => d.Approval).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.ApprovalId)
                .HasConstraintName("FK_AL_Approval");

            entity.HasOne(d => d.Assessment).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.AssessmentId)
                .HasConstraintName("FK_AL_Assessment");

            entity.HasOne(d => d.Evidence).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.EvidenceId)
                .HasConstraintName("FK_AL_Evidence");

            entity.HasOne(d => d.Initiative).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.InitiativeId)
                .HasConstraintName("FK_AL_Initiative");

            entity.HasOne(d => d.Proposal).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.ProposalId)
                .HasConstraintName("FK_AL_Proposal");
        });

        modelBuilder.Entity<CoreCourse>(entity =>
        {
            entity.HasKey(e => e.CourseCode);

            entity.ToTable("Core_Course");

            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RequiredForProgram)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.CourseCodeNavigation).WithOne(p => p.CoreCourse)
                .HasForeignKey<CoreCourse>(d => d.CourseCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Core_Course");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseCode);

            entity.ToTable("Course");

            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CourseDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CourseLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CourseOffering>(entity =>
        {
            entity.HasKey(e => new { e.CourseCode, e.SemesterId, e.SectionId });

            entity.ToTable("Course_Offering");

            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.SectionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SectionID");
            entity.Property(e => e.DeliveryMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InstructorId).HasColumnName("InstructorID");
            entity.Property(e => e.OfferingStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Open", "DF_CO_Status");

            entity.HasOne(d => d.CourseCodeNavigation).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.CourseCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CO_Course");

            entity.HasOne(d => d.Instructor).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CO_Instructor");

            entity.HasOne(d => d.Semester).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CO_Semester");

            entity.HasMany(d => d.Ta).WithMany(p => p.CourseOfferings)
                .UsingEntity<Dictionary<string, object>>(
                    "OfferingTum",
                    r => r.HasOne<TeachingAssistant>().WithMany()
                        .HasForeignKey("Taid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_OTA_TA"),
                    l => l.HasOne<CourseOffering>().WithMany()
                        .HasForeignKey("CourseCode", "SemesterId", "SectionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_OTA_Offering"),
                    j =>
                    {
                        j.HasKey("CourseCode", "SemesterId", "SectionId", "Taid");
                        j.ToTable("Offering_TA");
                        j.IndexerProperty<string>("CourseCode")
                            .HasMaxLength(20)
                            .IsUnicode(false);
                        j.IndexerProperty<int>("SemesterId").HasColumnName("SemesterID");
                        j.IndexerProperty<string>("SectionId")
                            .HasMaxLength(20)
                            .IsUnicode(false)
                            .HasColumnName("SectionID");
                        j.IndexerProperty<int>("Taid").HasColumnName("TAID");
                    });
        });

        modelBuilder.Entity<CourseRequisite>(entity =>
        {
            entity.HasKey(e => new { e.CourseCode, e.RequisiteCode });

            entity.ToTable("Course_Requisite");

            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RequisiteCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RequisiteType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.CourseCodeNavigation).WithMany(p => p.CourseRequisiteCourseCodeNavigations)
                .HasForeignKey(d => d.CourseCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CR_Course");

            entity.HasOne(d => d.RequisiteCodeNavigation).WithMany(p => p.CourseRequisiteRequisiteCodeNavigations)
                .HasForeignKey(d => d.RequisiteCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CR_Requisite");
        });

        modelBuilder.Entity<CurriculumReviewer>(entity =>
        {
            entity.HasKey(e => e.MemberId);

            entity.ToTable("Curriculum_Reviewer");

            entity.Property(e => e.MemberId)
                .ValueGeneratedNever()
                .HasColumnName("MemberID");
            entity.Property(e => e.ReviewAuthorityLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReviewDomain)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithOne(p => p.CurriculumReviewer)
                .HasForeignKey<CurriculumReviewer>(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reviewer_Member");
        });

        modelBuilder.Entity<CurriculumVersion>(entity =>
        {
            entity.HasKey(e => new { e.ProgramId, e.VersionLabel, e.AcademicYear });

            entity.ToTable("Curriculum_Version");

            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.VersionLabel)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AcademicYear)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EffectivePeriod)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VersionStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Draft", "DF_CV_Status");

            entity.HasOne(d => d.Program).WithMany(p => p.CurriculumVersions)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CV_Program");
        });

        modelBuilder.Entity<Dean>(entity =>
        {
            entity.HasKey(e => e.MemberId);

            entity.ToTable("Dean");

            entity.Property(e => e.MemberId)
                .ValueGeneratedNever()
                .HasColumnName("MemberID");
            entity.Property(e => e.ApprovalAuthorityScope)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithOne(p => p.Dean)
                .HasForeignKey<Dean>(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Dean_Member");

            entity.HasMany(d => d.Semesters).WithMany(p => p.Deans)
                .UsingEntity<Dictionary<string, object>>(
                    "DeanTerm",
                    r => r.HasOne<Semester>().WithMany()
                        .HasForeignKey("SemesterId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DT_Semester"),
                    l => l.HasOne<Dean>().WithMany()
                        .HasForeignKey("DeanId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DT_Dean"),
                    j =>
                    {
                        j.HasKey("DeanId", "SemesterId");
                        j.ToTable("Dean_Term");
                        j.IndexerProperty<int>("DeanId").HasColumnName("DeanID");
                        j.IndexerProperty<int>("SemesterId").HasColumnName("SemesterID");
                    });
        });

        modelBuilder.Entity<ElectiveCourse>(entity =>
        {
            entity.HasKey(e => e.CourseCode);

            entity.ToTable("Elective_Course");

            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ElectivePool)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MinSelectionRule)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.CourseCodeNavigation).WithOne(p => p.ElectiveCourse)
                .HasForeignKey<ElectiveCourse>(d => d.CourseCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Elective_Course");
        });

        modelBuilder.Entity<Evidence>(entity =>
        {
            entity.ToTable("Evidence");

            entity.Property(e => e.EvidenceId).HasColumnName("EvidenceID");
            entity.Property(e => e.ArtifactType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EvidenceDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.FilePathOrUrl)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("FilePathOrURL");
            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.UploadDate).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_EV_Upload");

            entity.HasOne(d => d.Initiative).WithMany(p => p.Evidences)
                .HasForeignKey(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EV_Initiative");

            entity.HasOne(d => d.Milestone).WithMany(p => p.Evidences)
                .HasForeignKey(d => new { d.InitiativeId, d.MilestoneSeqNo })
                .HasConstraintName("FK_EV_Milestone");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.ToTable("Faculty");

            entity.HasIndex(e => e.FacultyName, "UQ_Faculty_Name").IsUnique();

            entity.HasIndex(e => e.DeanId, "UX_Faculty_DeanID")
                .IsUnique()
                .HasFilter("([DeanID] IS NOT NULL)");

            entity.Property(e => e.FacultyId).HasColumnName("FacultyID");
            entity.Property(e => e.DeanId).HasColumnName("DeanID");
            entity.Property(e => e.FacultyDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.FacultyName)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Dean).WithOne(p => p.Faculty)
                .HasForeignKey<Faculty>(d => d.DeanId)
                .HasConstraintName("FK_Faculty_Dean");
        });

        modelBuilder.Entity<Ilo>(entity =>
        {
            entity.HasKey(e => new { e.CourseCode, e.Ilocode });

            entity.ToTable("ILO");

            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Ilocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ILOCode");
            entity.Property(e => e.CognitiveLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ilostatement)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("ILOStatement");

            entity.HasOne(d => d.CourseCodeNavigation).WithMany(p => p.Ilos)
                .HasForeignKey(d => d.CourseCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ILO_Course");
        });

        modelBuilder.Entity<InPersonTraining>(entity =>
        {
            entity.HasKey(e => e.SessionId);

            entity.ToTable("In_Person_Training");

            entity.Property(e => e.SessionId)
                .ValueGeneratedNever()
                .HasColumnName("SessionID");
            entity.Property(e => e.Campus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequiredEquipment)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Venue)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Session).WithOne(p => p.InPersonTraining)
                .HasForeignKey<InPersonTraining>(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IPT_Session");
        });

        modelBuilder.Entity<InitiativeMember>(entity =>
        {
            entity.HasKey(e => new { e.InitiativeId, e.MemberId });

            entity.ToTable("Initiative_Member");

            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.MemberRole)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Initiative).WithMany(p => p.InitiativeMembers)
                .HasForeignKey(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IM_Initiative");

            entity.HasOne(d => d.Member).WithMany(p => p.InitiativeMembers)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IM_Member");
        });

        modelBuilder.Entity<InnovationInitiative>(entity =>
        {
            entity.HasKey(e => e.InitiativeId);

            entity.ToTable("Innovation_Initiative");

            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.AssessmentId).HasColumnName("AssessmentID");
            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FacultyId).HasColumnName("FacultyID");
            entity.Property(e => e.InitiativeDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.InitiativeStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Draft", "DF_II_Status");
            entity.Property(e => e.Motivation)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_II_RegDate");
            entity.Property(e => e.SectionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SectionID");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.SubmitterId).HasColumnName("SubmitterID");
            entity.Property(e => e.TargetStartSemesterId).HasColumnName("TargetStartSemesterID");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Assessment).WithMany(p => p.InnovationInitiatives)
                .HasForeignKey(d => d.AssessmentId)
                .HasConstraintName("FK_II_Assessment");

            entity.HasOne(d => d.Faculty).WithMany(p => p.InnovationInitiatives)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_II_Faculty");

            entity.HasOne(d => d.Submitter).WithMany(p => p.InnovationInitiatives)
                .HasForeignKey(d => d.SubmitterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_II_Submitter");

            entity.HasOne(d => d.TargetStartSemester).WithMany(p => p.InnovationInitiatives)
                .HasForeignKey(d => d.TargetStartSemesterId)
                .HasConstraintName("FK_II_TargetStart");

            entity.HasOne(d => d.CourseOffering).WithMany(p => p.InnovationInitiatives)
                .HasForeignKey(d => new { d.CourseCode, d.SemesterId, d.SectionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_II_Offering");

            entity.HasMany(d => d.Tools).WithMany(p => p.Initiatives)
                .UsingEntity<Dictionary<string, object>>(
                    "InitiativeTool",
                    r => r.HasOne<Tool>().WithMany()
                        .HasForeignKey("ToolId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_IT_Tool"),
                    l => l.HasOne<InnovationInitiative>().WithMany()
                        .HasForeignKey("InitiativeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_IT_Initiative"),
                    j =>
                    {
                        j.HasKey("InitiativeId", "ToolId");
                        j.ToTable("Initiative_Tool");
                        j.IndexerProperty<int>("InitiativeId").HasColumnName("InitiativeID");
                        j.IndexerProperty<int>("ToolId").HasColumnName("ToolID");
                    });
        });

        modelBuilder.Entity<MemberAccessScope>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.AccessScope });

            entity.ToTable("Member_Access_Scope");

            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.AccessScope)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithMany(p => p.MemberAccessScopes)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MAS_Member");
        });

        modelBuilder.Entity<MethodologyChange>(entity =>
        {
            entity.HasKey(e => e.InitiativeId);

            entity.ToTable("Methodology_Change");

            entity.Property(e => e.InitiativeId)
                .ValueGeneratedNever()
                .HasColumnName("InitiativeID");
            entity.Property(e => e.DeliveryChange)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.PedagogicalApproach)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceFramework)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Initiative).WithOne(p => p.MethodologyChange)
                .HasForeignKey<MethodologyChange>(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MC_Initiative");
        });

        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(e => new { e.InitiativeId, e.SeqNo });

            entity.ToTable("Milestone");

            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.MilestoneDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.MilestoneStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Pending", "DF_MS_Status");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Initiative).WithMany(p => p.Milestones)
                .HasForeignKey(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MS_Initiative");
        });

        modelBuilder.Entity<ModificationProposal>(entity =>
        {
            entity.HasKey(e => e.ProposalId);

            entity.ToTable("Modification_Proposal");

            entity.Property(e => e.ProposalId).HasColumnName("ProposalID");
            entity.Property(e => e.AcademicYear)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AssessmentId).HasColumnName("AssessmentID");
            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CurrentStateSummary)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ModificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.ProposedStateSummary)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ProposerId).HasColumnName("ProposerID");
            entity.Property(e => e.RevisedForApprovalId).HasColumnName("RevisedForApprovalID");
            entity.Property(e => e.Rationale)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.SubmissionDate).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_MP_SubDate");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.VersionLabel)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Assessment).WithMany(p => p.ModificationProposals)
                .HasForeignKey(d => d.AssessmentId)
                .HasConstraintName("FK_MP_Assessment");

            entity.HasOne(d => d.CourseCodeNavigation).WithMany(p => p.ModificationProposals)
                .HasForeignKey(d => d.CourseCode)
                .HasConstraintName("FK_MP_Course");

            entity.HasOne(d => d.Program).WithMany(p => p.ModificationProposals)
                .HasForeignKey(d => d.ProgramId)
                .HasConstraintName("FK_MP_Program");

            entity.HasOne(d => d.Proposer).WithMany(p => p.ModificationProposals)
                .HasForeignKey(d => d.ProposerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MP_Proposer");

            entity.HasOne(d => d.CurriculumVersion).WithMany(p => p.ModificationProposals)
                .HasForeignKey(d => new { d.ProgramId, d.VersionLabel, d.AcademicYear })
                .HasConstraintName("FK_MP_Version");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_N_Created")
                .HasColumnType("datetime");
            entity.Property(e => e.MessageContent)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Urgency)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<NotificationRecipient>(entity =>
        {
            entity.HasKey(e => new { e.NotificationId, e.MemberId });

            entity.ToTable("Notification_Recipient");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.MemberId).HasColumnName("MemberID");

            entity.HasOne(d => d.Member).WithMany(p => p.NotificationRecipients)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NR_Member");

            entity.HasOne(d => d.Notification).WithMany(p => p.NotificationRecipients)
                .HasForeignKey(d => d.NotificationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NR_Notification");
        });

        modelBuilder.Entity<OnlineTraining>(entity =>
        {
            entity.HasKey(e => e.SessionId);

            entity.ToTable("Online_Training");

            entity.Property(e => e.SessionId)
                .ValueGeneratedNever()
                .HasColumnName("SessionID");
            entity.Property(e => e.MeetingLink)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.TrainingPlatform)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Session).WithOne(p => p.OnlineTraining)
                .HasForeignKey<OnlineTraining>(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OT_Session");
        });

        modelBuilder.Entity<OutcomeAssessment>(entity =>
        {
            entity.HasKey(e => e.AssessmentId);

            entity.ToTable("Outcome_Assessment");

            entity.Property(e => e.AssessmentId).HasColumnName("AssessmentID");
            entity.Property(e => e.AnalysisNotes)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.AssessmentDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.AttainedValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CorrectiveAction)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Ilocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ILOCode");
            entity.Property(e => e.Instrument)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MappingId).HasColumnName("MappingID");
            entity.Property(e => e.SectionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SectionID");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.TargetMet).HasComputedColumnSql("(case when [AttainedValue]>=[TargetThreshold] then CONVERT([bit],(1)) else CONVERT([bit],(0)) end)", true);
            entity.Property(e => e.TargetThreshold).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Mapping).WithMany(p => p.OutcomeAssessments)
                .HasForeignKey(d => d.MappingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OA_Mapping");

            entity.HasOne(d => d.Ilo).WithMany(p => p.OutcomeAssessments)
                .HasForeignKey(d => new { d.CourseCode, d.Ilocode })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OA_ILO");

            entity.HasOne(d => d.CourseOffering).WithMany(p => p.OutcomeAssessments)
                .HasForeignKey(d => new { d.CourseCode, d.SemesterId, d.SectionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OA_Offering");
        });

        modelBuilder.Entity<OutcomeMapping>(entity =>
        {
            entity.HasKey(e => e.MappingId);

            entity.ToTable("Outcome_Mapping");

            entity.HasIndex(e => new { e.CourseCode, e.Ilocode, e.ProgramId, e.Plocode }, "UQ_OM_Link").IsUnique();

            entity.Property(e => e.MappingId).HasColumnName("MappingID");
            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CoverageLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ilocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ILOCode");
            entity.Property(e => e.MappingStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Pending", "DF_OM_Status");
            entity.Property(e => e.Plocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLOCode");
            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");

            entity.HasOne(d => d.Ilo).WithMany(p => p.OutcomeMappings)
                .HasForeignKey(d => new { d.CourseCode, d.Ilocode })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OM_ILO");

            entity.HasOne(d => d.Plo).WithMany(p => p.OutcomeMappings)
                .HasForeignKey(d => new { d.ProgramId, d.Plocode })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OM_PLO");
        });

        modelBuilder.Entity<OutcomeReport>(entity =>
        {
            entity.HasKey(e => e.ReportId);

            entity.ToTable("Outcome_Report");

            entity.Property(e => e.ReportId).HasColumnName("ReportID");
            entity.Property(e => e.BaselineValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.MetricType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QualitativeSummary)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.QuantitativeValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");

            entity.HasOne(d => d.Initiative).WithMany(p => p.OutcomeReports)
                .HasForeignKey(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OR_Initiative");

            entity.HasOne(d => d.Semester).WithMany(p => p.OutcomeReports)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OR_Semester");
        });

        modelBuilder.Entity<Plo>(entity =>
        {
            entity.HasKey(e => new { e.ProgramId, e.Plocode });

            entity.ToTable("PLO");

            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.Plocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLOCode");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Plostatement)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PLOStatement");

            entity.HasOne(d => d.Program).WithMany(p => p.Plos)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PLO_Program");
        });

        modelBuilder.Entity<Program>(entity =>
        {
            entity.ToTable("Program");

            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.DegreeLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FacultyId).HasColumnName("FacultyID");
            entity.Property(e => e.ProgramDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ProgramName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.StandardDuration)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Faculty).WithMany(p => p.Programs)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Program_Faculty");
        });

        modelBuilder.Entity<ReviewerCommittee>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.CommitteeMembership });

            entity.ToTable("Reviewer_Committee");

            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.CommitteeMembership)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithMany(p => p.ReviewerCommittees)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RC_Reviewer");
        });

        modelBuilder.Entity<Semester>(entity =>
        {
            entity.ToTable("Semester");

            entity.HasIndex(e => new { e.SemesterName, e.AcademicYear }, "UQ_Semester_NameYear").IsUnique();

            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.AcademicYear)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SemesterName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StudentFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId);

            entity.ToTable("Student_Feedback");

            entity.Property(e => e.FeedbackId).HasColumnName("FeedbackID");
            entity.Property(e => e.CategorySentiment)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CollectionMethod)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FeedbackComment)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");

            entity.HasOne(d => d.Initiative).WithMany(p => p.StudentFeedbacks)
                .HasForeignKey(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SF_Initiative");

            entity.HasOne(d => d.Semester).WithMany(p => p.StudentFeedbacks)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SF_Semester");
        });

        modelBuilder.Entity<TeachingAssistant>(entity =>
        {
            entity.HasKey(e => e.MemberId);

            entity.ToTable("Teaching_Assistant");

            entity.Property(e => e.MemberId)
                .ValueGeneratedNever()
                .HasColumnName("MemberID");
            entity.Property(e => e.AssistantLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SupervisorId).HasColumnName("SupervisorID");

            entity.HasOne(d => d.Member).WithOne(p => p.TeachingAssistant)
                .HasForeignKey<TeachingAssistant>(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TA_Member");

            entity.HasOne(d => d.Supervisor).WithMany(p => p.TeachingAssistants)
                .HasForeignKey(d => d.SupervisorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TA_Supervisor");
        });

        modelBuilder.Entity<TeachingMethodology>(entity =>
        {
            entity.HasKey(e => e.ToolId);

            entity.ToTable("Teaching_Methodology");

            entity.Property(e => e.ToolId)
                .ValueGeneratedNever()
                .HasColumnName("ToolID");
            entity.Property(e => e.OriginatingFramework)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceSource)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RequiredResources)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.Tool).WithOne(p => p.TeachingMethodology)
                .HasForeignKey<TeachingMethodology>(d => d.ToolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TM_Tool");
        });

        modelBuilder.Entity<Tool>(entity =>
        {
            entity.ToTable("Tool");

            entity.HasIndex(e => e.ToolName, "UQ_Tool_Name").IsUnique();

            entity.Property(e => e.ToolId).HasColumnName("ToolID");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ToolDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ToolName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ToolStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Under Review", "DF_Tool_Status");
        });

        modelBuilder.Entity<TrainingRequirement>(entity =>
        {
            entity.HasKey(e => e.RequirementId);

            entity.ToTable("Training_Requirement");

            entity.Property(e => e.RequirementId).HasColumnName("RequirementID");
            entity.Property(e => e.InitiativeId).HasColumnName("InitiativeID");
            entity.Property(e => e.IsMandatory).HasDefaultValue(true, "DF_TR_Mand");
            entity.Property(e => e.RequirementDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.TargetAudience)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ToolId).HasColumnName("ToolID");

            entity.HasOne(d => d.Initiative).WithMany(p => p.TrainingRequirements)
                .HasForeignKey(d => d.InitiativeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TR_Initiative");

            entity.HasOne(d => d.Tool).WithMany(p => p.TrainingRequirements)
                .HasForeignKey(d => d.ToolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TR_Tool");
        });

        modelBuilder.Entity<TrainingSession>(entity =>
        {
            entity.HasKey(e => e.SessionId);

            entity.ToTable("Training_Session");

            entity.Property(e => e.SessionId).HasColumnName("SessionID");
            entity.Property(e => e.SessionDescription)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.SessionStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Scheduled", "DF_TS_Status");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ToolId).HasColumnName("ToolID");
            entity.Property(e => e.Topic)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Trainer)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Tool).WithMany(p => p.TrainingSessions)
                .HasForeignKey(d => d.ToolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TS_Tool");

            entity.HasMany(d => d.Members).WithMany(p => p.Sessions)
                .UsingEntity<Dictionary<string, object>>(
                    "SessionAttendance",
                    r => r.HasOne<AcademicMember>().WithMany()
                        .HasForeignKey("MemberId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SA_Member"),
                    l => l.HasOne<TrainingSession>().WithMany()
                        .HasForeignKey("SessionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SA_Session"),
                    j =>
                    {
                        j.HasKey("SessionId", "MemberId");
                        j.ToTable("Session_Attendance");
                        j.IndexerProperty<int>("SessionId").HasColumnName("SessionID");
                        j.IndexerProperty<int>("MemberId").HasColumnName("MemberID");
                    });
        });

        modelBuilder.Entity<UniversityManagement>(entity =>
        {
            entity.HasKey(e => e.MemberId);

            entity.ToTable("University_Management");

            entity.Property(e => e.MemberId)
                .ValueGeneratedNever()
                .HasColumnName("MemberID");
            entity.Property(e => e.DecisionAuthorityLevel)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.GovernanceScope)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ManagementTitle)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithOne(p => p.UniversityManagement)
                .HasForeignKey<UniversityManagement>(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UM_Member");
        });

        modelBuilder.Entity<VersionCourse>(entity =>
        {
            entity.HasKey(e => new { e.ProgramId, e.VersionLabel, e.AcademicYear, e.CourseCode });

            entity.ToTable("Version_Course");

            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.VersionLabel)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AcademicYear)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CourseCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IsMandatory).HasDefaultValue(true, "DF_VC_Mandatory");

            entity.HasOne(d => d.CourseCodeNavigation).WithMany(p => p.VersionCourses)
                .HasForeignKey(d => d.CourseCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VC_Course");

            entity.HasOne(d => d.CurriculumVersion).WithMany(p => p.VersionCourses)
                .HasForeignKey(d => new { d.ProgramId, d.VersionLabel, d.AcademicYear })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VC_Version");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
