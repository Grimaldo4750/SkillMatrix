using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Domain.Repositories.Organization;

/// <summary>Data access for internal levels of a job position.</summary>
public interface IJobPositionLevelRepository : ICatalogRepository<JobPositionLevel>
{
    /// <summary>Indicates whether another level of the same job position already uses an ordinal.</summary>
    /// <param name="ordinal">The ordinal to test.</param>
    /// <param name="jobPositionId">Identifier of the job position that bounds uniqueness.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true" /> when the ordinal is already taken within the job position.</returns>
    Task<bool> OrdinalExistsAsync(
        int ordinal,
        Guid jobPositionId,
        Guid? excludingId,
        CancellationToken cancellationToken);
}
