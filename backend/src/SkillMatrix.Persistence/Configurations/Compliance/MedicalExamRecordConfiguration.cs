using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps records of medical examinations performed in connection with psychosocial risk.
/// Confidential, following the same access rule as psychosocial assessments.
/// </summary>
public sealed class MedicalExamRecordConfiguration : EntityConfiguration<MedicalExamRecord>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "MedicalExamRecords";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<MedicalExamRecord> builder)
    {
        builder.Property(record => record.ExamType).IsRequired().HasMaxLength(NameLength);
        builder.Property(record => record.PerformedOn).IsRequired();
        builder.Property(record => record.ResultSummary).HasMaxLength(DescriptionLength);

        builder.HasOne(record => record.Employee)
            .WithMany()
            .HasForeignKey(record => record.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(record => record.Document)
            .WithMany()
            .HasForeignKey(record => record.DocumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(record => record.EmployeeId);
    }
}
