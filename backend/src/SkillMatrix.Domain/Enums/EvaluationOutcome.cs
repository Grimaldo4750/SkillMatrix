namespace SkillMatrix.Domain.Enums;

/// <summary>The result of a competency evaluation.</summary>
public enum EvaluationOutcome
{
    /// <summary>The person demonstrated the assessed proficiency.</summary>
    Achieved = 1,

    /// <summary>The person did not demonstrate the assessed proficiency.</summary>
    NotAchieved = 2,
}
