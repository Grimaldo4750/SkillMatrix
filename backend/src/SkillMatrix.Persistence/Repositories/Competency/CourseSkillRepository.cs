using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>
/// Data access for the skills a course grants. Uniqueness is the composite of course and skill,
/// already enforced by the table's unique index, so <see cref="CodeExistsAsync" /> always
/// reports no match.
/// </summary>
public sealed class CourseSkillRepository : CatalogRepositoryBase<CourseSkill>, ICourseSkillRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public CourseSkillRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <inheritdoc />
    public Task<bool> IsLinkedAsync(Guid courseId, Guid skillId, Guid? excludingId, CancellationToken cancellationToken) =>
        Set.AnyAsync(
            courseSkill => courseSkill.CourseId == courseId
                && courseSkill.SkillId == skillId
                && (excludingId == null || courseSkill.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<CourseSkill> ApplyParentFilter(IQueryable<CourseSkill> query, Guid? parentId) =>
        parentId is { } courseId ? query.Where(courseSkill => courseSkill.CourseId == courseId) : query;
}
