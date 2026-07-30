namespace SkillMatrix.Domain.Enums;

/// <summary>Whether a training agent belongs to the company or is contracted externally.</summary>
public enum TrainingAgentKind
{
    /// <summary>An employee of the company who delivers training.</summary>
    Internal = 1,

    /// <summary>A contracted provider that must hold a current labour-authority registration.</summary>
    External = 2,
}
