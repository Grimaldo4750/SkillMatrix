using SkillMatrix.Domain.Common;

namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Reports what refers to a record, so a handler can refuse a deactivation or a deletion and
/// tell the caller exactly what stands in the way rather than cascading the change.
/// </summary>
public interface IDependencyGuard
{
    /// <summary>Finds the active records that refer to the given record.</summary>
    /// <typeparam name="TEntity">The kind of record being examined.</typeparam>
    /// <param name="id">Identifier of the record being examined.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The referring types and their counts, empty when nothing refers to it.</returns>
    Task<IReadOnlyList<BlockingReference>> FindActiveReferencesAsync<TEntity>(
        Guid id,
        CancellationToken cancellationToken)
        where TEntity : Entity;
}
