using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Common;

namespace SkillMatrix.Persistence;

/// <summary>
/// Restricts every read of a tenant-scoped entity to the organization resolved for the current
/// request.
///
/// The filter is applied by walking the model rather than by being repeated in each entity's
/// configuration. That is deliberate: a filter written per configuration is a filter that the
/// next entity someone adds will silently not have, and the omission is invisible until it
/// becomes a disclosure across organizations. Here, implementing the marker is what places an
/// entity behind the partition, so the model itself decides coverage.
/// </summary>
public static class TenantQueryFilters
{
    /// <summary>Applies the organization filter to every tenant-scoped entity in the model.</summary>
    /// <param name="modelBuilder">The model being built.</param>
    /// <param name="tenantContext">The organization the current request runs within.</param>
    public static void Apply(ModelBuilder modelBuilder, ITenantContext tenantContext)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(tenantContext);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ITenantScoped).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(BuildFilter(entityType.ClrType, tenantContext));
        }
    }

    // Reads as: entity => !tenantContext.IsResolved || entity.TenantId == tenantContext.TenantId
    //
    // The unresolved branch passes everything through, which is what lets a global administrator
    // who nominated no organization read across all of them, and what lets design-time model
    // building proceed with no request to resolve from. Both context members are read through
    // the captured instance rather than baked in as constants, so the filter reflects the
    // organization of the request that runs the query and not of the one that built the model.
    private static LambdaExpression BuildFilter(Type entityClrType, ITenantContext tenantContext)
    {
        var entity = Expression.Parameter(entityClrType, "entity");
        var context = Expression.Constant(tenantContext);

        var isResolved = Expression.Property(context, nameof(ITenantContext.IsResolved));
        var resolvedTenant = Expression.Property(context, nameof(ITenantContext.TenantId));
        var entityTenant = Expression.Property(entity, nameof(ITenantScoped.TenantId));

        var body = Expression.OrElse(
            Expression.Not(isResolved),
            Expression.Equal(entityTenant, resolvedTenant));

        return Expression.Lambda(body, entity);
    }
}
