namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of a delivered instance of a course.</summary>
public enum CourseSessionStatus
{
    /// <summary>Scheduled but not yet started.</summary>
    Planned = 1,

    /// <summary>Under way.</summary>
    InProgress = 2,

    /// <summary>Finished. The only state from which labour skill certificates may be issued.</summary>
    Completed = 3,

    /// <summary>Called off before completion.</summary>
    Cancelled = 4,
}
