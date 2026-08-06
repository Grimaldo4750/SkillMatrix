using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps psychosocial risk identification and analysis campaigns.</summary>
public sealed class PsychosocialCampaignConfiguration : EntityConfiguration<PsychosocialCampaign>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "PsychosocialCampaigns";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<PsychosocialCampaign> builder)
    {
        builder.Property(campaign => campaign.Instrument).IsRequired();
        builder.Property(campaign => campaign.PeriodStart).IsRequired();
        builder.Property(campaign => campaign.PeriodEnd).IsRequired();
        builder.Property(campaign => campaign.Status).IsRequired();
        builder.Property(campaign => campaign.Scope).HasMaxLength(DescriptionLength);

        builder.HasIndex(campaign => campaign.PlantId);
    }
}
