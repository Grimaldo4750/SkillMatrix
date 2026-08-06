using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Persistence.Configurations.People;

/// <summary>Maps recorded moves between job position levels.</summary>
public sealed class PromotionConfiguration : EntityConfiguration<Promotion>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.PeopleSchema;

    /// <inheritdoc />
    protected override string TableName => "Promotions";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Promotion> builder)
    {
        builder.Property(promotion => promotion.EffectiveDate).IsRequired();
        builder.Property(promotion => promotion.Justification).IsRequired().HasMaxLength(ReasonLength);
        builder.Property(promotion => promotion.RequirementEvaluationSnapshot).IsRequired();

        builder.HasOne(promotion => promotion.Employee)
            .WithMany()
            .HasForeignKey(promotion => promotion.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(promotion => promotion.FromJobPositionLevel)
            .WithMany()
            .HasForeignKey(promotion => promotion.FromJobPositionLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(promotion => promotion.ToJobPositionLevel)
            .WithMany()
            .HasForeignKey(promotion => promotion.ToJobPositionLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(promotion => promotion.EmployeeId);
    }
}
