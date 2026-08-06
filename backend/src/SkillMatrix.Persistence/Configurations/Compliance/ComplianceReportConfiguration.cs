using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps the periodic report of issued labour skill certificates.</summary>
public sealed class ComplianceReportConfiguration : EntityConfiguration<ComplianceReport>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "ComplianceReports";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<ComplianceReport> builder)
    {
        builder.Property(report => report.PeriodStart).IsRequired();
        builder.Property(report => report.PeriodEnd).IsRequired();
        builder.Property(report => report.Status).IsRequired();
        builder.Property(report => report.TotalCertificates).IsRequired();

        builder.HasMany(report => report.Items)
            .WithOne(item => item.ComplianceReport)
            .HasForeignKey(item => item.ComplianceReportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(report => report.PlantId);
    }
}
