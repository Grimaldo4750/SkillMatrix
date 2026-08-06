using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Repositories.People;

/// <summary>Data access for the association between workers and identity provider accounts.</summary>
public interface IEmployeeIdentityRepository : IWriteRepository<EmployeeIdentity>
{
    /// <summary>Finds the association an account belongs to, where one exists.</summary>
    /// <param name="userId">Identifier of the account at the identity provider.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The association, or <see langword="null" /> when the account is linked to none.</returns>
    Task<EmployeeIdentity?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Finds the association a worker belongs to, where one exists.</summary>
    /// <param name="employeeId">Identifier of the worker.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The association, or <see langword="null" /> when the worker is linked to none.</returns>
    Task<EmployeeIdentity?> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken);

    /// <summary>Indicates whether an account is already linked to some worker.</summary>
    /// <param name="userId">Identifier of the account at the identity provider.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true" /> when the account is already linked.</returns>
    Task<bool> UserIsLinkedAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Finds the worker an account belongs to, without materializing the association.</summary>
    /// <param name="userId">Identifier of the account at the identity provider.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The worker's identifier, or <see langword="null" /> when the account is linked to none.</returns>
    Task<Guid?> GetEmployeeIdForUserAsync(Guid userId, CancellationToken cancellationToken);
}
