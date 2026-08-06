using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Persistence;

/// <summary>
/// The session over the SkillMatrix database. Every object is schema-qualified, because the
/// database is expected to join a larger multi-system database later and nothing here may
/// assume exclusive ownership of it.
/// </summary>
public sealed class SkillMatrixDbContext : DbContext
{
    /// <summary>Name of the schema holding the organizational structure.</summary>
    public const string OrganizationSchema = "Organization";

    /// <summary>Name of the schema holding the workforce master and its history.</summary>
    public const string PeopleSchema = "People";

    /// <summary>Name of the schema holding skills, courses, and their records.</summary>
    public const string CompetencySchema = "Competency";

    /// <summary>Name of the schema holding the regulatory artifacts.</summary>
    public const string ComplianceSchema = "Compliance";

    /// <summary>Name of the schema holding the risk matrix and its assessments.</summary>
    public const string RiskSchema = "Risk";

    /// <summary>Name of the schema holding evidence documents and the audit trail.</summary>
    public const string EvidenceSchema = "Evidence";

    private readonly ITenantContext tenantContext;

    /// <summary>Creates the session with the supplied options and the resolved organization.</summary>
    /// <param name="options">Provider and behaviour options for the session.</param>
    /// <param name="tenantContext">
    /// The organization the current request runs within. Design-time tooling has no request to
    /// resolve one from, so a context reporting none resolved is supplied instead and the tenant
    /// filter passes everything through.
    /// </param>
    public SkillMatrixDbContext(DbContextOptions<SkillMatrixDbContext> options, ITenantContext? tenantContext = null)
        : base(options) => this.tenantContext = tenantContext ?? new NullTenantContext();

    /// <summary>Work centres.</summary>
    public DbSet<Plant> Plants => Set<Plant>();

    /// <summary>Areas of a work centre.</summary>
    public DbSet<Area> Areas => Set<Area>();

    /// <summary>Departments of an area.</summary>
    public DbSet<Department> Departments => Set<Department>();

    /// <summary>Production lines of a department.</summary>
    public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();

    /// <summary>Shifts operated at a work centre.</summary>
    public DbSet<Shift> Shifts => Set<Shift>();

    /// <summary>Job positions of a department.</summary>
    public DbSet<JobPosition> JobPositions => Set<JobPosition>();

    /// <summary>Internal levels of a job position.</summary>
    public DbSet<JobPositionLevel> JobPositionLevels => Set<JobPositionLevel>();

    /// <summary>The workforce master.</summary>
    public DbSet<Employee> Employees => Set<Employee>();

    /// <summary>Placement history of the workforce.</summary>
    public DbSet<EmployeeAssignment> EmployeeAssignments => Set<EmployeeAssignment>();

    /// <summary>Recorded moves between job position levels.</summary>
    public DbSet<Promotion> Promotions => Set<Promotion>();

    /// <summary>Groupings of skills.</summary>
    public DbSet<SkillCategory> SkillCategories => Set<SkillCategory>();

    /// <summary>Competencies held on the ILUO scale.</summary>
    public DbSet<Skill> Skills => Set<Skill>();

    /// <summary>Minimum staffing requirements of a skill.</summary>
    public DbSet<SkillCoverageRequirement> SkillCoverageRequirements => Set<SkillCoverageRequirement>();

    /// <summary>Requirement profiles of job position levels.</summary>
    public DbSet<JobPositionRequirement> JobPositionRequirements => Set<JobPositionRequirement>();

    /// <summary>Training courses.</summary>
    public DbSet<Course> Courses => Set<Course>();

    /// <summary>Links between a course and the skills it grants.</summary>
    public DbSet<CourseSkill> CourseSkills => Set<CourseSkill>();

    /// <summary>Whoever delivers training.</summary>
    public DbSet<TrainingAgent> TrainingAgents => Set<TrainingAgent>();

    /// <summary>Kinds of certification.</summary>
    public DbSet<CertificationType> CertificationTypes => Set<CertificationType>();

    /// <summary>Topics workers must be made aware of.</summary>
    public DbSet<AwarenessTopic> AwarenessTopics => Set<AwarenessTopic>();

    /// <summary>Delivered instances of a course.</summary>
    public DbSet<CourseSession> CourseSessions => Set<CourseSession>();

    /// <summary>Participation in delivered sessions.</summary>
    public DbSet<CourseSessionAttendee> CourseSessionAttendees => Set<CourseSessionAttendee>();

    /// <summary>Cells of the skills matrix.</summary>
    public DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();

    /// <summary>Append-only records of competency assessments.</summary>
    public DbSet<SkillEvaluation> SkillEvaluations => Set<SkillEvaluation>();

    /// <summary>Certifications held by workers.</summary>
    public DbSet<Certification> Certifications => Set<Certification>();

    /// <summary>Acknowledgements of awareness topics.</summary>
    public DbSet<AwarenessAcknowledgement> AwarenessAcknowledgements => Set<AwarenessAcknowledgement>();

    /// <summary>Official thematic areas.</summary>
    public DbSet<ThematicArea> ThematicAreas => Set<ThematicArea>();

    /// <summary>Official specific occupations.</summary>
    public DbSet<SpecificOccupation> SpecificOccupations => Set<SpecificOccupation>();

    /// <summary>Mixed training, instruction and productivity commissions.</summary>
    public DbSet<MixedCommission> MixedCommissions => Set<MixedCommission>();

    /// <summary>Members of the mixed commissions.</summary>
    public DbSet<MixedCommissionMember> MixedCommissionMembers => Set<MixedCommissionMember>();

    /// <summary>Training plans filed with the labour authority.</summary>
    public DbSet<TrainingPlan> TrainingPlans => Set<TrainingPlan>();

    /// <summary>Courses scheduled within a training plan.</summary>
    public DbSet<TrainingPlanItem> TrainingPlanItems => Set<TrainingPlanItem>();

    /// <summary>Issued labour skill certificates.</summary>
    public DbSet<LaborSkillCertificate> LaborSkillCertificates => Set<LaborSkillCertificate>();

    /// <summary>Periodic reports of issued certificates.</summary>
    public DbSet<ComplianceReport> ComplianceReports => Set<ComplianceReport>();

    /// <summary>Certificates included in a report.</summary>
    public DbSet<ComplianceReportItem> ComplianceReportItems => Set<ComplianceReportItem>();

    /// <summary>Psychosocial risk campaigns.</summary>
    public DbSet<PsychosocialCampaign> PsychosocialCampaigns => Set<PsychosocialCampaign>();

    /// <summary>Individual psychosocial results.</summary>
    public DbSet<PsychosocialAssessment> PsychosocialAssessments => Set<PsychosocialAssessment>();

    /// <summary>Evaluations of the organizational environment.</summary>
    public DbSet<OrganizationalEnvironmentEvaluation> OrganizationalEnvironmentEvaluations =>
        Set<OrganizationalEnvironmentEvaluation>();

    /// <summary>Control measures adopted against psychosocial risk.</summary>
    public DbSet<PsychosocialControlMeasure> PsychosocialControlMeasures => Set<PsychosocialControlMeasure>();

    /// <summary>Records of severe traumatic events.</summary>
    public DbSet<SevereTraumaticEventRecord> SevereTraumaticEventRecords => Set<SevereTraumaticEventRecord>();

    /// <summary>Records of medical examinations.</summary>
    public DbSet<MedicalExamRecord> MedicalExamRecords => Set<MedicalExamRecord>();

    /// <summary>Levels of the probability scale.</summary>
    public DbSet<RiskProbabilityLevel> RiskProbabilityLevels => Set<RiskProbabilityLevel>();

    /// <summary>Levels of the impact scale.</summary>
    public DbSet<RiskImpactLevel> RiskImpactLevels => Set<RiskImpactLevel>();

    /// <summary>Score bands of the risk matrix.</summary>
    public DbSet<RiskThreshold> RiskThresholds => Set<RiskThreshold>();

    /// <summary>Risk assessments of job position levels.</summary>
    public DbSet<JobPositionRiskAssessment> JobPositionRiskAssessments => Set<JobPositionRiskAssessment>();

    /// <summary>Classifications of evidence documents.</summary>
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();

    /// <summary>Evidence document metadata.</summary>
    public DbSet<Document> Documents => Set<Document>();

    /// <summary>The single system-wide audit trail.</summary>
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    /// <summary>Applies every entity configuration declared in this assembly.</summary>
    /// <param name="modelBuilder">The builder describing the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        TenantQueryFilters.Apply(modelBuilder, tenantContext);

        base.OnModelCreating(modelBuilder);
    }

    /// <summary>
    /// Records the owning organization on every new tenant-scoped record, then commits. Stamping
    /// happens here rather than in a handler for the same reason the creation instant does: it is
    /// infrastructural, it must be applied to every write without exception, and doing it at the
    /// single point where writes leave the application means a value supplied by a caller can
    /// never reach the column.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>How many rows were written.</returns>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTenantOnNewRecords();

        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampTenantOnNewRecords()
    {
        if (!tenantContext.IsResolved)
        {
            return;
        }

        foreach (var entry in ChangeTracker.Entries<ITenantScoped>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.StampTenant(tenantContext.TenantId);
            }
        }
    }
}
