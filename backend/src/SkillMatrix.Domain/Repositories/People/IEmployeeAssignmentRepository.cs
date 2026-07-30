using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Repositories.People;

/// <summary>
/// Data access for placement history. Assignments are appended and closed, never edited, so no
/// modification operation is exposed beyond closing the open period.
/// </summary>
public interface IEmployeeAssignmentRepository : IReadRepository<EmployeeAssignment>
{
    /// <summary>Stages a new assignment period for insertion.</summary>
    /// <param name="entity">The assignment to open.</param>
    void Add(EmployeeAssignment entity);

    /// <summary>Stages the closing of an assignment period.</summary>
    /// <param name="entity">The assignment whose end date was set.</param>
    void Close(EmployeeAssignment entity);

    /// <summary>Retrieves the currently open assignment of a worker.</summary>
    /// <param name="employeeId">Identifier of the worker.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The open assignment, or nothing when the worker has none.</returns>
    Task<EmployeeAssignment?> GetOpenAsync(Guid employeeId, CancellationToken cancellationToken);

    /// <summary>Retrieves the placement history of a worker, most recent first.</summary>
    /// <param name="employeeId">Identifier of the worker.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The assignments of the worker.</returns>
    Task<IReadOnlyList<EmployeeAssignment>> GetHistoryAsync(
        Guid employeeId,
        CancellationToken cancellationToken);
}
