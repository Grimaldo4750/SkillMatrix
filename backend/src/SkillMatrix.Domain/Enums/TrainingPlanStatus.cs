namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of a training plan submitted to the labour authority.</summary>
public enum TrainingPlanStatus
{
    /// <summary>Being prepared.</summary>
    Draft = 1,

    /// <summary>Endorsed by the mixed commission.</summary>
    Approved = 2,

    /// <summary>Filed with the labour authority.</summary>
    Submitted = 3,

    /// <summary>Its period has ended.</summary>
    Closed = 4,
}
