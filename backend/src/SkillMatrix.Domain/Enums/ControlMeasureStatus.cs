namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of a control measure adopted in response to an identified risk.</summary>
public enum ControlMeasureStatus
{
    /// <summary>Agreed but not yet started.</summary>
    Planned = 1,

    /// <summary>Being carried out.</summary>
    InProgress = 2,

    /// <summary>Carried out and evidenced.</summary>
    Completed = 3,

    /// <summary>Abandoned before completion.</summary>
    Cancelled = 4,
}
