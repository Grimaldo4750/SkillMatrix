using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps the inclusion of one labour skill certificate in one filed report.</summary>
public sealed class ComplianceReportItemConfiguration : EntityConfiguration<ComplianceReportItem>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "ComplianceReportItems";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<ComplianceReportItem> builder)
    {
        builder.HasOne(item => item.LaborSkillCertificate)
            .WithMany()
            .HasForeignKey(item => item.LaborSkillCertificateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("TenantId", "LaborSkillCertificateId").IsUnique();
    }
}
