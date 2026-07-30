using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Repositories;

/// <summary>The read and write operations a catalog entity needs, combined for convenience.</summary>
/// <typeparam name="TEntity">The catalog entity the repository serves.</typeparam>
public interface ICatalogRepository<TEntity> : IReadRepository<TEntity>, IWriteRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Indicates whether another record already uses a code within the given scope.</summary>
    /// <param name="code">The code to test.</param>
    /// <param name="scopeId">Identifier of the parent that bounds uniqueness, where one applies.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the code is already taken.</returns>
    Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken);
}
