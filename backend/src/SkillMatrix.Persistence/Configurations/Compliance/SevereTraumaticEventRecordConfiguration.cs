using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps records of severe traumatic events. Confidential, following the same access rule as
/// psychosocial assessments.
/// </summary>
public sealed class SevereTraumaticEventRecordConfiguration : EntityConfiguration<SevereTraumaticEventRecord>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "SevereTraumaticEventRecords";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<SevereTraumaticEventRecord> builder)
    {
        builder.Property(record => record.EventDate).IsRequired();
        builder.Property(record => record.ReportedOn).IsRequired();
        builder.Property(record => record.ReferralMade).IsRequired();
        builder.Property(record => record.ReferralDetail).HasMaxLength(DescriptionLength);
        builder.Property(record => record.FollowUpStatus).HasMaxLength(DescriptionLength);

        builder.HasOne(record => record.Employee)
            .WithMany()
            .HasForeignKey(record => record.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(record => record.EmployeeId);
    }
}
