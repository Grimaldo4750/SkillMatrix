namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of a certification held by an employee.</summary>
public enum CertificationStatus
{
    /// <summary>Currently valid.</summary>
    Valid = 1,

    /// <summary>Past its expiry date.</summary>
    Expired = 2,

    /// <summary>Withdrawn by the issuer before expiry.</summary>
    Revoked = 3,

    /// <summary>Replaced by a renewal or a correction that references it.</summary>
    Superseded = 4,
}
