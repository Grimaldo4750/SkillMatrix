using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>
/// A physical manufacturing site and the legal work centre named on every labour skill
/// certificate it issues. Headcount thresholds measured against a plant determine which
/// psychosocial-risk and mixed-commission obligations apply to it.
/// </summary>
public sealed class Plant : TenantEntity
{
    /// <summary>Short code that identifies the plant, unique across all plants.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the plant.</summary>
    public required string Name { get; set; }

    /// <summary>Registered company name that appears on legal documents.</summary>
    public required string LegalName { get; set; }

    /// <summary>Federal taxpayer registry code of the legal entity operating the plant.</summary>
    public required Rfc Rfc { get; set; }

    /// <summary>Street address of the work centre.</summary>
    public required string Address { get; set; }

    /// <summary>Time zone identifier the presentation layer uses to render dates of this plant.</summary>
    public required string TimeZoneId { get; set; }

    /// <summary>Areas belonging to the plant.</summary>
    public ICollection<Area> Areas { get; } = [];

    /// <summary>Shifts operated at the plant.</summary>
    public ICollection<Shift> Shifts { get; } = [];
}
