using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Common;

namespace SkillMatrix.Persistence.Configurations;

/// <summary>
/// Applies the entity base contract to every mapped type: the identifier, the active state, the
/// concurrency token, and the creation instant. Nothing else infrastructural is mapped, because
/// actor attribution and modification instants live in the audit trail.
/// </summary>
/// <typeparam name="TEntity">The entity being configured.</typeparam>
public abstract class EntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity
{
    /// <summary>Longest a short code may be.</summary>
    protected const int CodeLength = 32;

    /// <summary>Longest a common name may be.</summary>
    protected const int NameLength = 200;

    /// <summary>Longest a description may be.</summary>
    protected const int DescriptionLength = 1000;

    /// <summary>Longest a free-text reason or justification may be.</summary>
    protected const int ReasonLength = 500;

    /// <summary>The schema the entity belongs to.</summary>
    protected abstract string Schema { get; }

    /// <summary>The plural table name the entity is stored in.</summary>
    protected abstract string TableName { get; }

    /// <summary>Applies the base contract and then the specifics of the entity.</summary>
    /// <param name="builder">The builder describing the entity.</param>
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable(TableName, Schema);
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Id).ValueGeneratedNever();
        builder.Property(entity => entity.IsActive).IsRequired();
        builder.Property(entity => entity.CreatedOn).IsRequired();
        builder.Property(entity => entity.RowVersion).IsRowVersion();
        builder.HasIndex(entity => entity.IsActive);

        // Declared once here rather than in each configuration, so that an entity placed behind
        // the tenant partition cannot be mapped without its owning organization.
        if (typeof(ITenantScoped).IsAssignableFrom(typeof(TEntity)))
        {
            builder.Property(nameof(ITenantScoped.TenantId)).IsRequired();
            builder.HasIndex(nameof(ITenantScoped.TenantId));
        }

        ConfigureEntity(builder);
    }

    /// <summary>Applies the mapping specific to the entity.</summary>
    /// <param name="builder">The builder describing the entity.</param>
    protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);
}
