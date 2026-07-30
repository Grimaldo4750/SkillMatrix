namespace SkillMatrix.Domain.Enums;

/// <summary>
/// The fixed four-level ILUO competency scale used across the skills matrix. The numeric values
/// establish the ordering that every gap, coverage, and eligibility rule compares against.
/// </summary>
public enum ProficiencyLevel
{
    /// <summary>In training: the person is learning the task and does not perform it alone.</summary>
    InTraining = 1,

    /// <summary>Limited: the person performs the task under supervision.</summary>
    Limited = 2,

    /// <summary>Unassisted: the person performs the task independently and to standard.</summary>
    Unassisted = 3,

    /// <summary>Owner: the person performs the task independently and is qualified to train others.</summary>
    Owner = 4,
}
