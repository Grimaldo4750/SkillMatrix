using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps dated acknowledgements of an awareness topic.</summary>
public sealed class AwarenessAcknowledgementConfiguration : EntityConfiguration<AwarenessAcknowledgement>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "AwarenessAcknowledgements";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<AwarenessAcknowledgement> builder)
    {
        builder.Property(acknowledgement => acknowledgement.AcknowledgedOn).IsRequired();

        builder.HasOne(acknowledgement => acknowledgement.Employee)
            .WithMany()
            .HasForeignKey(acknowledgement => acknowledgement.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(acknowledgement => acknowledgement.Document)
            .WithMany()
            .HasForeignKey(acknowledgement => acknowledgement.DocumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(acknowledgement => new
            {
                acknowledgement.AwarenessTopicId,
                acknowledgement.EmployeeId,
                acknowledgement.AcknowledgedOn,
            })
            .IsUnique();
    }
}
