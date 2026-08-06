using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Domain.Repositories.Competency;

/// <summary>Data access for minimum staffing requirements of a skill.</summary>
public interface ISkillCoverageRequirementRepository : ICatalogRepository<SkillCoverageRequirement>
{
    /// <summary>Indicates whether a requirement already exists for the given skill, line, and shift.</summary>
    /// <param name="skillId">Identifier of the constrained skill.</param>
    /// <param name="productionLineId">Identifier of the production line.</param>
    /// <param name="shiftId">Identifier of the shift.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the triple is already recorded.</returns>
    Task<bool> ExistsForAsync(
        Guid skillId,
        Guid productionLineId,
        Guid shiftId,
        Guid? excludingId,
        CancellationToken cancellationToken);
}
