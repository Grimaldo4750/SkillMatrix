using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Repositories;

/// <summary>
/// Read operations shared by every entity. A repository performs data access only: it never
/// evaluates a business rule and never decides whether an operation is permitted.
/// </summary>
/// <typeparam name="TEntity">The entity the repository serves.</typeparam>
public interface IReadRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Retrieves one record by identifier.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The record, or nothing when no record carries the identifier.</returns>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Retrieves a materialized page of records matching the supplied criteria.</summary>
    /// <param name="query">Filter, sort, and paging criteria.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The page of records and the total number that match.</returns>
    Task<PagedResult<TEntity>> GetPageAsync(CatalogQuery query, CancellationToken cancellationToken);

    /// <summary>Indicates whether a record with the given identifier exists.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the record exists.</returns>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Counts the records matching the supplied criteria.</summary>
    /// <param name="query">Filter criteria. Paging and sorting are ignored.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>How many records match.</returns>
    Task<int> CountAsync(CatalogQuery query, CancellationToken cancellationToken);
}
