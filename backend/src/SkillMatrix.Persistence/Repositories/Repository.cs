using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Repositories;

namespace SkillMatrix.Persistence.Repositories;

/// <summary>
/// Base data access shared by every entity: retrieve, add, update, remove, exists, count, and
/// paginate. All query composition stays inside this layer — no <see cref="IQueryable{T}" />
/// escapes it, and materialization happens before a method returns.
/// </summary>
/// <typeparam name="TEntity">The entity the repository serves.</typeparam>
public abstract class Repository<TEntity> : IReadRepository<TEntity>, IWriteRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>The session the repository reads from and stages changes on.</summary>
    protected SkillMatrixDbContext Context { get; }

    /// <summary>The table the repository serves.</summary>
    protected DbSet<TEntity> Set { get; }

    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    protected Repository(SkillMatrixDbContext context)
    {
        Context = context;
        Set = context.Set<TEntity>();
    }

    /// <inheritdoc />
    public virtual Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Set.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public virtual Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        Set.AnyAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public virtual Task<int> CountAsync(CatalogQuery query, CancellationToken cancellationToken) =>
        Filter(Set.AsNoTracking(), query).CountAsync(cancellationToken);

    /// <inheritdoc />
    public virtual async Task<PagedResult<TEntity>> GetPageAsync(
        CatalogQuery query,
        CancellationToken cancellationToken)
    {
        var filtered = Filter(Set.AsNoTracking(), query);
        var totalCount = await filtered.CountAsync(cancellationToken);

        var items = await Sort(filtered, query)
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TEntity>(items, totalCount, query.PageIndex, query.PageSize);
    }

    /// <inheritdoc />
    public virtual void Add(TEntity entity) => Set.Add(entity);

    /// <inheritdoc />
    public virtual void Update(TEntity entity) => Set.Update(entity);

    /// <inheritdoc />
    public virtual void Remove(TEntity entity) => Set.Remove(entity);

    /// <inheritdoc />
    public virtual void SetExpectedVersion(TEntity entity, byte[] expectedRowVersion) =>
        Context.Entry(entity).Property(nameof(Entity.RowVersion)).OriginalValue = expectedRowVersion;

    /// <summary>Applies the active-state, parent, and free-text filters a catalog query carries.</summary>
    /// <param name="query">The base query to filter.</param>
    /// <param name="criteria">The criteria supplied by the caller.</param>
    /// <returns>The filtered, still-deferred query.</returns>
    protected virtual IQueryable<TEntity> Filter(IQueryable<TEntity> query, CatalogQuery criteria)
    {
        if (criteria.IsActive is { } isActive)
        {
            query = query.Where(entity => entity.IsActive == isActive);
        }

        query = ApplyParentFilter(query, criteria.ParentId);

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            query = ApplySearch(query, criteria.Search);
        }

        return query;
    }

    /// <summary>Restricts the query to one parent, for entities that have one.</summary>
    /// <param name="query">The query to restrict.</param>
    /// <param name="parentId">Identifier of the parent to restrict to, when supplied.</param>
    /// <returns>The restricted query, or the same query when the entity has no parent.</returns>
    protected virtual IQueryable<TEntity> ApplyParentFilter(IQueryable<TEntity> query, Guid? parentId) =>
        query;

    /// <summary>Restricts the query to records matching the free-text search term.</summary>
    /// <param name="query">The query to restrict.</param>
    /// <param name="search">The trimmed, non-empty search term.</param>
    /// <returns>The restricted query. The base implementation performs no filtering.</returns>
    protected virtual IQueryable<TEntity> ApplySearch(IQueryable<TEntity> query, string search) =>
        query;

    /// <summary>Orders the query per the requested sort field and direction.</summary>
    /// <param name="query">The query to order.</param>
    /// <param name="criteria">The criteria supplied by the caller.</param>
    /// <returns>The ordered query. The base implementation orders by creation instant.</returns>
    protected virtual IQueryable<TEntity> Sort(IQueryable<TEntity> query, CatalogQuery criteria) =>
        criteria.SortDescending
            ? query.OrderByDescending(entity => entity.CreatedOn)
            : query.OrderBy(entity => entity.CreatedOn);
}
