namespace SkillMatrix.Domain.Enums;

/// <summary>How a training course is delivered.</summary>
public enum CourseModality
{
    /// <summary>Delivered in a classroom setting.</summary>
    Classroom = 1,

    /// <summary>Delivered at the workstation while performing the work.</summary>
    OnTheJob = 2,

    /// <summary>Delivered remotely through an online platform.</summary>
    Online = 3,

    /// <summary>Combines classroom or online delivery with on-the-job practice.</summary>
    Mixed = 4,
}
