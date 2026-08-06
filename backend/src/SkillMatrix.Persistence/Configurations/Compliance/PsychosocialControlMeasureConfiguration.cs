using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps control measures adopted against identified psychosocial risk.</summary>
public sealed class PsychosocialControlMeasureConfiguration : EntityConfiguration<PsychosocialControlMeasure>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "PsychosocialControlMeasures";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<PsychosocialControlMeasure> builder)
    {
        builder.Property(measure => measure.Description).IsRequired().HasMaxLength(DescriptionLength);
        builder.Property(measure => measure.DueDate).IsRequired();
        builder.Property(measure => measure.Status).IsRequired();

        builder.HasOne(measure => measure.ResponsibleEmployee)
            .WithMany()
            .HasForeignKey(measure => measure.ResponsibleEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(measure => measure.Document)
            .WithMany()
            .HasForeignKey(measure => measure.DocumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(measure => measure.PsychosocialCampaignId);
    }
}
