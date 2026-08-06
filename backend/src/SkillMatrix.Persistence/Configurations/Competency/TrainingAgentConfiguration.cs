using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>
/// Maps whoever delivers training. Which fields are required for an internal versus an external
/// agent is a handler-level rule, because the two shapes share one table by design.
/// </summary>
public sealed class TrainingAgentConfiguration : EntityConfiguration<TrainingAgent>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "TrainingAgents";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<TrainingAgent> builder)
    {
        builder.Property(agent => agent.Kind).IsRequired();
        builder.Property(agent => agent.LegalName).HasMaxLength(NameLength);
        builder.Property(agent => agent.StpsRegistrationNumber).HasMaxLength(CodeLength);

        builder.Property(agent => agent.Rfc)
            .HasMaxLength(13)
            .HasConversion(
                rfc => rfc == null ? null : rfc.Value.Value,
                value => value == null ? null : Rfc.CreateForLegalEntity(value));

        builder.HasOne(agent => agent.Employee)
            .WithMany()
            .HasForeignKey(agent => agent.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
