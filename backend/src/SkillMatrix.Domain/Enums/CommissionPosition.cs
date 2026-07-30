namespace SkillMatrix.Domain.Enums;

/// <summary>The office a member holds within a mixed commission.</summary>
public enum CommissionPosition
{
    /// <summary>Presides over the commission. Exactly one is required for activation.</summary>
    President = 1,

    /// <summary>Keeps the commission records. Exactly one is required for activation.</summary>
    Secretary = 2,

    /// <summary>Participates without holding an office.</summary>
    Member = 3,
}
