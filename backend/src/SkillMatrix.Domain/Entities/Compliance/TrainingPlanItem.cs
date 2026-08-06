using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>A course scheduled within a training plan, aimed at a level or a department.</summary>
public sealed class TrainingPlanItem : TenantEntity
{
    /// <summary>Identifier of the plan the item belongs to.</summary>
    public required Guid TrainingPlanId { get; set; }

    /// <summary>Identifier of the scheduled course.</summary>
    public required Guid CourseId { get; set; }

    /// <summary>Identifier of the targeted job position level, where the target is a level.</summary>
    public Guid? TargetJobPositionLevelId { get; set; }

    /// <summary>Identifier of the targeted department, where the target is a department.</summary>
    public Guid? TargetDepartmentId { get; set; }

    /// <summary>How many workers the item expects to train.</summary>
    public required int PlannedHeadcount { get; set; }

    /// <summary>Earliest day the course is expected to run.</summary>
    public required DateOnly ScheduledFrom { get; set; }

    /// <summary>Latest day the course is expected to run.</summary>
    public required DateOnly ScheduledTo { get; set; }

    /// <summary>The plan the item belongs to.</summary>
    public TrainingPlan? TrainingPlan { get; set; }

    /// <summary>The scheduled course.</summary>
    public Course? Course { get; set; }

    /// <summary>The targeted job position level.</summary>
    public JobPositionLevel? TargetJobPositionLevel { get; set; }

    /// <summary>The targeted department.</summary>
    public Department? TargetDepartment { get; set; }
}
