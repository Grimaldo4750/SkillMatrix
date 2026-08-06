using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps certifications held by workers.</summary>
public sealed class CertificationConfiguration : EntityConfiguration<Certification>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "Certifications";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Certification> builder)
    {
        builder.Property(certification => certification.FolioNumber).IsRequired().HasMaxLength(CodeLength);
        builder.Property(certification => certification.IssuedOn).IsRequired();
        builder.Property(certification => certification.IssuingBodyName).HasMaxLength(NameLength);
        builder.Property(certification => certification.Status).IsRequired();

        builder.HasOne(certification => certification.Employee)
            .WithMany()
            .HasForeignKey(certification => certification.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(certification => certification.CertificationType)
            .WithMany()
            .HasForeignKey(certification => certification.CertificationTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(certification => certification.IssuingTrainingAgent)
            .WithMany()
            .HasForeignKey(certification => certification.IssuingTrainingAgentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(certification => certification.Document)
            .WithMany()
            .HasForeignKey(certification => certification.DocumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(certification => certification.FolioNumber).IsUnique();
    }
}
