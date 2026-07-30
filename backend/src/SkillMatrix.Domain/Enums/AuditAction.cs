namespace SkillMatrix.Domain.Enums;

/// <summary>The kind of mutating operation recorded by an audit trail entry.</summary>
public enum AuditAction
{
    /// <summary>A record was inserted.</summary>
    Created = 1,

    /// <summary>An existing record was modified.</summary>
    Updated = 2,

    /// <summary>A record was placed in the inactive state without removing the row.</summary>
    Deactivated = 3,

    /// <summary>A record was returned to the active state.</summary>
    Activated = 4,

    /// <summary>A non-regulated record with no dependents was removed from the table.</summary>
    HardDeleted = 5,
}
