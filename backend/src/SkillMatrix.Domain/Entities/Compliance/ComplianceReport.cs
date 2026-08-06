using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// The periodic list of labour skill certificates issued by a work centre, filed with the
/// labour authority. Once submitted it is a legal filing and is no longer modifiable.
/// </summary>
public sealed class ComplianceReport : TenantEntity
{
    /// <summary>Identifier of the reporting work centre.</summary>
    public required Guid PlantId { get; set; }

    /// <summary>First day of the reported period.</summary>
    public required DateOnly PeriodStart { get; set; }

    /// <summary>Last day of the reported period.</summary>
    public required DateOnly PeriodEnd { get; set; }

    /// <summary>Lifecycle state of the report.</summary>
    public ComplianceReportStatus Status { get; set; } = ComplianceReportStatus.Draft;

    /// <summary>Date the report was filed with the labour authority.</summary>
    public DateOnly? SubmittedOn { get; set; }

    /// <summary>How many certificates the report accounts for.</summary>
    public int TotalCertificates { get; set; }

    /// <summary>The reporting work centre.</summary>
    public Plant? Plant { get; set; }

    /// <summary>Certificates included in the report.</summary>
    public ICollection<ComplianceReportItem> Items { get; } = [];
}
