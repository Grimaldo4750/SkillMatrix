using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Repositories.Compliance;

/// <summary>Data access for mixed training, instruction and productivity commissions.</summary>
public interface IMixedCommissionRepository : ICatalogRepository<MixedCommission>
{
    /// <summary>Indicates whether a work centre already has a commission in the given status.</summary>
    /// <param name="plantId">Identifier of the work centre.</param>
    /// <param name="status">The status to check for.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the work centre already has a commission in that status.</returns>
    Task<bool> HasCommissionInStatusAsync(
        Guid plantId,
        MixedCommissionStatus status,
        Guid? excludingId,
        CancellationToken cancellationToken);
}
