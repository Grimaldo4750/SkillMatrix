using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Domain.Common;

/// <summary>
/// The entity types whose rows are never removed from the database, whether or not other
/// records reference them. A regulated record that is absent cannot be distinguished by an
/// inspector from one that was never created, so deletion is refused rather than guarded.
///
/// Two further types are listed here for a related but distinct reason: the official
/// labour-authority catalogs, whose values are quoted verbatim inside issued certificates and
/// would orphan those quotations if removed.
/// </summary>
public static class RegulatedEntities
{
    private static readonly HashSet<Type> Types =
    [
        typeof(Plant),
        typeof(Employee),
        typeof(EmployeeAssignment),
        typeof(Promotion),
        typeof(EmployeeSkill),
        typeof(SkillEvaluation),
        typeof(Certification),
        typeof(CourseSession),
        typeof(CourseSessionAttendee),
        typeof(AwarenessAcknowledgement),
        typeof(ThematicArea),
        typeof(SpecificOccupation),
        typeof(MixedCommission),
        typeof(MixedCommissionMember),
        typeof(TrainingPlan),
        typeof(TrainingPlanItem),
        typeof(LaborSkillCertificate),
        typeof(ComplianceReport),
        typeof(ComplianceReportItem),
        typeof(PsychosocialCampaign),
        typeof(PsychosocialAssessment),
        typeof(OrganizationalEnvironmentEvaluation),
        typeof(PsychosocialControlMeasure),
        typeof(SevereTraumaticEventRecord),
        typeof(MedicalExamRecord),
        typeof(JobPositionRiskAssessment),
        typeof(Document),
        typeof(AuditEntry),
    ];

    private static readonly HashSet<Type> FixedSizeConfiguration =
    [
        typeof(RiskProbabilityLevel),
        typeof(RiskImpactLevel),
        typeof(RiskThreshold),
    ];

    /// <summary>Indicates whether a hard delete of the given entity type must be refused.</summary>
    /// <param name="entityType">The entity type the operation targets.</param>
    /// <returns><see langword="true"/> when the type is regulated and never removable.</returns>
    public static bool IsRegulated(Type entityType) => Types.Contains(entityType);

    /// <summary>
    /// Indicates whether the given entity type belongs to a fixed-size configuration set. These
    /// are not regulated records, but removing one would leave the risk matrix incomplete, so no
    /// delete operation is exposed for them either.
    /// </summary>
    /// <param name="entityType">The entity type the operation targets.</param>
    /// <returns><see langword="true"/> when the type belongs to a fixed-size set.</returns>
    public static bool IsFixedSizeConfiguration(Type entityType) =>
        FixedSizeConfiguration.Contains(entityType);

    /// <summary>Indicates whether a hard delete may be exposed for the given entity type at all.</summary>
    /// <param name="entityType">The entity type the operation targets.</param>
    /// <returns><see langword="true"/> when the type may be hard-deleted once it has no dependents.</returns>
    public static bool AllowsHardDelete(Type entityType) =>
        !IsRegulated(entityType) && !IsFixedSizeConfiguration(entityType);
}
