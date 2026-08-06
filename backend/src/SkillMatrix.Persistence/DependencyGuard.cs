using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Common;

namespace SkillMatrix.Persistence;

/// <summary>
/// Resolves what actively references a record by walking the entity model's foreign keys
/// rather than by a hand-written case per entity type, so a new relationship is covered the
/// moment it is mapped.
/// </summary>
public sealed class DependencyGuard : IDependencyGuard
{
    private static readonly MethodInfo CountActiveGenericMethod = typeof(DependencyGuard)
        .GetMethod(nameof(CountActiveAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;

    private readonly SkillMatrixDbContext context;

    /// <summary>Creates the guard over the given session.</summary>
    /// <param name="context">The session the guard reads the model and data from.</param>
    public DependencyGuard(SkillMatrixDbContext context) => this.context = context;

    /// <inheritdoc />
    public async Task<IReadOnlyList<BlockingReference>> FindActiveReferencesAsync<TEntity>(
        Guid id,
        CancellationToken cancellationToken)
        where TEntity : Entity
    {
        var entityType = context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} is not part of the model.");

        var references = new List<BlockingReference>();

        foreach (var foreignKey in entityType.GetReferencingForeignKeys())
        {
            var dependentClrType = foreignKey.DeclaringEntityType.ClrType;

            if (!typeof(Entity).IsAssignableFrom(dependentClrType) || foreignKey.Properties.Count != 1)
            {
                // Not an Entity-derived table (for example a many-to-many bridge with no
                // lifecycle of its own), or a composite key this system never configures.
                continue;
            }

            var fkPropertyName = foreignKey.Properties[0].Name;

            var count = (int)await (Task<int>)CountActiveGenericMethod
                .MakeGenericMethod(dependentClrType)
                .Invoke(this, [fkPropertyName, id, cancellationToken])!;

            if (count > 0)
            {
                references.Add(new BlockingReference(dependentClrType.Name, count));
            }
        }

        return references;
    }

    private Task<int> CountActiveAsync<TDependent>(
        string fkPropertyName,
        Guid id,
        CancellationToken cancellationToken)
        where TDependent : Entity
    {
        var predicate = BuildActiveReferencePredicate<TDependent>(fkPropertyName, id);

        return context.Set<TDependent>().Where(predicate).CountAsync(cancellationToken);
    }

    private static Expression<Func<TDependent, bool>> BuildActiveReferencePredicate<TDependent>(
        string fkPropertyName,
        Guid id)
        where TDependent : Entity
    {
        var parameter = Expression.Parameter(typeof(TDependent), "entity");
        var fkProperty = Expression.Property(parameter, fkPropertyName);

        Expression idValue = fkProperty.Type == typeof(Guid)
            ? Expression.Constant(id)
            : Expression.Convert(Expression.Constant(id), fkProperty.Type);

        var fkMatches = Expression.Equal(fkProperty, idValue);
        var isActive = Expression.Property(parameter, nameof(Entity.IsActive));
        var body = Expression.AndAlso(isActive, fkMatches);

        return Expression.Lambda<Func<TDependent, bool>>(body, parameter);
    }
}
