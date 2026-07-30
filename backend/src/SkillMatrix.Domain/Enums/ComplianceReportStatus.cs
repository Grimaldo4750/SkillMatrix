namespace SkillMatrix.Domain.Enums;

/// <summary>The lifecycle state of the periodic report of issued labour skill certificates.</summary>
public enum ComplianceReportStatus
{
    /// <summary>Being assembled.</summary>
    Draft = 1,

    /// <summary>Filed with the labour authority and no longer modifiable.</summary>
    Submitted = 2,
}
