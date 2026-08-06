using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Domain.Repositories.Compliance;

/// <summary>Data access for members of a mixed commission.</summary>
public interface IMixedCommissionMemberRepository : ICatalogRepository<MixedCommissionMember>
{
    /// <summary>
    /// Indicates whether the employee already holds a membership of the commission whose period
    /// overlaps the given one.
    /// </summary>
    /// <param name="mixedCommissionId">Identifier of the commission.</param>
    /// <param name="employeeId">Identifier of the employee.</param>
    /// <param name="memberFrom">First day of the candidate membership period.</param>
    /// <param name="memberTo">Last day of the candidate membership period, when it has one.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when an overlapping membership already exists.</returns>
    Task<bool> HasOverlappingMembershipAsync(
        Guid mixedCommissionId,
        Guid employeeId,
        DateOnly memberFrom,
        DateOnly? memberTo,
        Guid? excludingId,
        CancellationToken cancellationToken);

    /// <summary>Retrieves every active member of a commission.</summary>
    /// <param name="mixedCommissionId">Identifier of the commission.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The active members of the commission.</returns>
    Task<IReadOnlyList<MixedCommissionMember>> GetActiveMembersAsync(
        Guid mixedCommissionId,
        CancellationToken cancellationToken);
}
