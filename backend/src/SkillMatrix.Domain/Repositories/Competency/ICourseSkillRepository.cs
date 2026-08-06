using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Domain.Repositories.Competency;

/// <summary>Data access for the skills a course grants.</summary>
public interface ICourseSkillRepository : ICatalogRepository<CourseSkill>
{
    /// <summary>Indicates whether a skill is already linked to a course.</summary>
    /// <param name="courseId">Identifier of the granting course.</param>
    /// <param name="skillId">Identifier of the skill.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the link already exists.</returns>
    Task<bool> IsLinkedAsync(Guid courseId, Guid skillId, Guid? excludingId, CancellationToken cancellationToken);
}
