using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Domain.Repositories.Competency;

/// <summary>Data access for the requirement profile of a job position level.</summary>
public interface IJobPositionRequirementRepository : ICatalogRepository<JobPositionRequirement>
{
    /// <summary>Indicates whether a skill is already required by a job position level.</summary>
    /// <param name="jobPositionLevelId">Identifier of the level the requirement belongs to.</param>
    /// <param name="skillId">Identifier of the required skill.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the skill is already required by the level.</returns>
    Task<bool> IsRequiredAsync(
        Guid jobPositionLevelId,
        Guid skillId,
        Guid? excludingId,
        CancellationToken cancellationToken);
}
