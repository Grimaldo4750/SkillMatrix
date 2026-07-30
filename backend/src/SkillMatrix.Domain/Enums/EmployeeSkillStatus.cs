namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of a cell of the skills matrix.</summary>
public enum EmployeeSkillStatus
{
    /// <summary>Held and currently valid.</summary>
    Valid = 1,

    /// <summary>Held but approaching its expiry date.</summary>
    ExpiringSoon = 2,

    /// <summary>Past its expiry date and no longer counts towards coverage.</summary>
    Expired = 3,

    /// <summary>Withdrawn following a re-evaluation.</summary>
    Revoked = 4,
}
