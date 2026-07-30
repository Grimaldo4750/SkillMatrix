namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of a mixed training, instruction and productivity commission.</summary>
public enum MixedCommissionStatus
{
    /// <summary>Being constituted. Membership rules are not enforced until activation.</summary>
    Draft = 1,

    /// <summary>Constituted and operating. Requires balanced representation and both officers.</summary>
    Active = 2,

    /// <summary>Its validity period has ended.</summary>
    Expired = 3,

    /// <summary>Wound up before the end of its validity period.</summary>
    Dissolved = 4,
}
