namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Commits the changes staged by repositories during one operation. Handlers state intent by
/// staging changes; the pipeline decides when they are written.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Writes every staged change as a single transaction.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>How many rows were affected.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
