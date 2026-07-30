namespace SkillMatrix.Domain.Enums;

/// <summary>The graded outcome of a psychosocial risk assessment. Confidential to the subject.</summary>
public enum PsychosocialRiskLevel
{
    /// <summary>No appreciable risk.</summary>
    Null = 1,

    /// <summary>Low risk.</summary>
    Low = 2,

    /// <summary>Medium risk.</summary>
    Medium = 3,

    /// <summary>High risk.</summary>
    High = 4,

    /// <summary>Very high risk.</summary>
    VeryHigh = 5,
}
