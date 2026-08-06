using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// A record that a worker was exposed to a severe traumatic event, the referral that followed,
/// and how it was followed up. Confidential to the subject.
/// </summary>
public sealed class SevereTraumaticEventRecord : TenantEntity
{
    /// <summary>Identifier of the affected worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Date the event occurred.</summary>
    public required DateOnly EventDate { get; set; }

    /// <summary>Date the event was reported.</summary>
    public required DateOnly ReportedOn { get; set; }

    /// <summary>Indicates that the worker was referred for attention.</summary>
    public bool ReferralMade { get; set; }

    /// <summary>Where the worker was referred and on what terms.</summary>
    public string? ReferralDetail { get; set; }

    /// <summary>How the referral was followed up.</summary>
    public string? FollowUpStatus { get; set; }

    /// <summary>The affected worker.</summary>
    public Employee? Employee { get; set; }
}
