using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Entities.Risk;

/// <summary>
/// A risk assessment of a job position level. The resolved score and band are stored rather
/// than recomputed, so that changing the scales later cannot silently restate a past
/// assessment. A re-assessment creates a new record instead of editing this one.
/// </summary>
public sealed class JobPositionRiskAssessment : TenantEntity
{
    /// <summary>Identifier of the assessed job position level.</summary>
    public required Guid JobPositionLevelId { get; set; }

    /// <summary>Identifier of the probability level chosen.</summary>
    public required Guid RiskProbabilityLevelId { get; set; }

    /// <summary>Identifier of the impact level chosen.</summary>
    public required Guid RiskImpactLevelId { get; set; }

    /// <summary>Product of the two chosen values, stored as resolved.</summary>
    public required int Score { get; set; }

    /// <summary>Identifier of the band the score resolved to at the time of assessment.</summary>
    public required Guid RiskThresholdId { get; set; }

    /// <summary>Date the assessment was carried out.</summary>
    public required DateOnly AssessedOn { get; set; }

    /// <summary>Identifier of the employee who carried out the assessment.</summary>
    public required Guid AssessedByEmployeeId { get; set; }

    /// <summary>Why the two levels were chosen.</summary>
    public required string Justification { get; set; }

    /// <summary>Date the assessment is due to be reviewed.</summary>
    public DateOnly? NextReviewOn { get; set; }

    /// <summary>The assessed job position level.</summary>
    public JobPositionLevel? JobPositionLevel { get; set; }

    /// <summary>The probability level chosen.</summary>
    public RiskProbabilityLevel? RiskProbabilityLevel { get; set; }

    /// <summary>The impact level chosen.</summary>
    public RiskImpactLevel? RiskImpactLevel { get; set; }

    /// <summary>The band the score resolved to.</summary>
    public RiskThreshold? RiskThreshold { get; set; }

    /// <summary>The employee who carried out the assessment.</summary>
    public Employee? AssessedByEmployee { get; set; }
}
