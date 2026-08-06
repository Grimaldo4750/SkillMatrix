using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>The inclusion of one labour skill certificate in one filed report.</summary>
public sealed class ComplianceReportItem : TenantEntity
{
    /// <summary>Identifier of the report the certificate is included in.</summary>
    public required Guid ComplianceReportId { get; set; }

    /// <summary>Identifier of the included certificate.</summary>
    public required Guid LaborSkillCertificateId { get; set; }

    /// <summary>The report the certificate is included in.</summary>
    public ComplianceReport? ComplianceReport { get; set; }

    /// <summary>The included certificate.</summary>
    public LaborSkillCertificate? LaborSkillCertificate { get; set; }
}
