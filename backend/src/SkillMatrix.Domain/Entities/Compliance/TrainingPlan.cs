using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// The plan and programs of training filed with the labour authority. Its period may not exceed
/// two years, which is the limit the official instrument sets.
/// </summary>
public sealed class TrainingPlan : TenantEntity
{
    /// <summary>Identifier of the work centre the plan covers.</summary>
    public required Guid PlantId { get; set; }

    /// <summary>Identifier of the commission that endorsed the plan.</summary>
    public required Guid MixedCommissionId { get; set; }

    /// <summary>Name given to the plan.</summary>
    public required string Name { get; set; }

    /// <summary>First day of the covered period.</summary>
    public required DateOnly PeriodStart { get; set; }

    /// <summary>Last day of the covered period, at most two years after the first.</summary>
    public required DateOnly PeriodEnd { get; set; }

    /// <summary>Lifecycle state of the plan.</summary>
    public TrainingPlanStatus Status { get; set; } = TrainingPlanStatus.Draft;

    /// <summary>Date the plan was filed with the labour authority.</summary>
    public DateOnly? SubmittedOn { get; set; }

    /// <summary>The work centre the plan covers.</summary>
    public Plant? Plant { get; set; }

    /// <summary>The commission that endorsed the plan.</summary>
    public MixedCommission? MixedCommission { get; set; }

    /// <summary>Courses scheduled within the plan.</summary>
    public ICollection<TrainingPlanItem> Items { get; } = [];
}
