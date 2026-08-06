using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Repositories;

namespace SkillMatrix.Persistence.Repositories;

/// <summary>
/// Base data access for catalog entities, adding code-uniqueness checking to the shared
/// repository operations. Each concrete repository states its own uniqueness scope, because
/// some catalogs are unique system-wide and others are unique only within a parent.
/// </summary>
/// <typeparam name="TEntity">The catalog entity the repository serves.</typeparam>
public abstract class CatalogRepositoryBase<TEntity> : Repository<TEntity>, ICatalogRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    protected CatalogRepositoryBase(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public abstract Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken);
}
