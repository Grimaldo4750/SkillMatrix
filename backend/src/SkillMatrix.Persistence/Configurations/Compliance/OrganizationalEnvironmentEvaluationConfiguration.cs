using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps the evaluation of the organizational environment.</summary>
public sealed class OrganizationalEnvironmentEvaluationConfiguration
    : EntityConfiguration<OrganizationalEnvironmentEvaluation>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "OrganizationalEnvironmentEvaluations";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<OrganizationalEnvironmentEvaluation> builder)
    {
        builder.Property(evaluation => evaluation.Scope).IsRequired().HasMaxLength(DescriptionLength);
        builder.Property(evaluation => evaluation.Result).IsRequired().HasMaxLength(DescriptionLength);
        builder.Property(evaluation => evaluation.EvaluatedOn).IsRequired();

        builder.HasIndex(evaluation => evaluation.PsychosocialCampaignId);
    }
}
