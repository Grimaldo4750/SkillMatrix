namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Decides whether a caller may read a particular employee record.
///
/// Two capabilities reach the same endpoint: one that grants any employee record, and one that
/// grants only one's own. The endpoint cannot distinguish them, so the narrowing happens here,
/// once, rather than in each handler that serves such an endpoint — and in the application layer
/// rather than the transport layer, because deciding who may read what is a business rule.
/// </summary>
public interface ISelfAccessNarrowing
{
    /// <summary>
    /// Refuses the operation unless the caller may read the given employee, which is so when they
    /// hold the broad capability, or when the record is the one their account is linked to.
    /// </summary>
    /// <param name="employeeId">Identifier of the employee being read.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>A task that completes when the caller is permitted.</returns>
    Task EnsureMayReadAsync(Guid employeeId, CancellationToken cancellationToken);
}
