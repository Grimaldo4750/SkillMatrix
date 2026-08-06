using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>
/// Data access for the requirement profile of a job position level. Uniqueness is the composite
/// of level and skill, already enforced by the table's unique index, so
/// <see cref="CodeExistsAsync" /> always reports no match.
/// </summary>
public sealed class JobPositionRequirementRepository
    : CatalogRepositoryBase<JobPositionRequirement>, IJobPositionRequirementRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public JobPositionRequirementRepository(SkillMatrixDbContext context)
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
    public Task<bool> IsRequiredAsync(
        Guid jobPositionLevelId,
        Guid skillId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            requirement => requirement.JobPositionLevelId == jobPositionLevelId
                && requirement.SkillId == skillId
                && (excludingId == null || requirement.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<JobPositionRequirement> ApplyParentFilter(
        IQueryable<JobPositionRequirement> query,
        Guid? parentId) =>
        parentId is { } levelId ? query.Where(requirement => requirement.JobPositionLevelId == levelId) : query;
}
