using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps the labour skill constancia. Every printed field is a plain snapshot column rather than
/// a live reference, so later edits to the worker, plant, course, or official catalogs can never
/// change what an already issued certificate says.
/// </summary>
public sealed class LaborSkillCertificateConfiguration : EntityConfiguration<LaborSkillCertificate>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "LaborSkillCertificates";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<LaborSkillCertificate> builder)
    {
        builder.Property(certificate => certificate.EmployeeFullNameSnapshot).IsRequired().HasMaxLength(NameLength);
        builder.Property(certificate => certificate.EmployeeCurpSnapshot).IsRequired().HasMaxLength(18);
        builder.Property(certificate => certificate.PlantLegalNameSnapshot).IsRequired().HasMaxLength(NameLength);
        builder.Property(certificate => certificate.PlantRfcSnapshot).IsRequired().HasMaxLength(13);
        builder.Property(certificate => certificate.CourseNameSnapshot).IsRequired().HasMaxLength(NameLength);
        builder.Property(certificate => certificate.DurationHoursSnapshot).IsRequired();
        builder.Property(certificate => certificate.PeriodFrom).IsRequired();
        builder.Property(certificate => certificate.PeriodTo).IsRequired();
        builder.Property(certificate => certificate.ThematicAreaCodeSnapshot).IsRequired().HasMaxLength(CodeLength);
        builder.Property(certificate => certificate.ThematicAreaNameSnapshot).IsRequired().HasMaxLength(NameLength);
        builder.Property(certificate => certificate.SpecificOccupationCodeSnapshot).IsRequired().HasMaxLength(CodeLength);
        builder.Property(certificate => certificate.SpecificOccupationNameSnapshot).IsRequired().HasMaxLength(NameLength);
        builder.Property(certificate => certificate.TrainingAgentNameSnapshot).IsRequired().HasMaxLength(NameLength);
        builder.Property(certificate => certificate.TrainingAgentRegistrationSnapshot).HasMaxLength(CodeLength);
        builder.Property(certificate => certificate.FolioNumber).IsRequired().HasMaxLength(CodeLength);
        builder.Property(certificate => certificate.IssuedOn).IsRequired();
        builder.Property(certificate => certificate.CorrectionReason).HasMaxLength(ReasonLength);

        builder.HasOne(certificate => certificate.CourseSession)
            .WithMany()
            .HasForeignKey(certificate => certificate.CourseSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(certificate => certificate.TrainingAgent)
            .WithMany()
            .HasForeignKey(certificate => certificate.TrainingAgentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(certificate => certificate.Document)
            .WithMany()
            .HasForeignKey(certificate => certificate.DocumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(certificate => certificate.FolioNumber).IsUnique();
        builder.HasIndex(certificate => certificate.EmployeeId);
    }
}
