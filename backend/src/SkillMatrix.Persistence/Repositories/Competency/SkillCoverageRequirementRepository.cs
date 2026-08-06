using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>
/// Data access for minimum staffing requirements of a skill. The entity has no code of its own —
/// uniqueness is the composite of skill, production line, and shift, already enforced by the
/// table's unique index — so <see cref="CodeExistsAsync" /> is not meaningful here and always
/// reports no match.
/// </summary>
public sealed class SkillCoverageRequirementRepository
    : CatalogRepositoryBase<SkillCoverageRequirement>, ISkillCoverageRequirementRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public SkillCoverageRequirementRepository(SkillMatrixDbContext context)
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
    public Task<bool> ExistsForAsync(
        Guid skillId,
        Guid productionLineId,
        Guid shiftId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            requirement => requirement.SkillId == skillId
                && requirement.ProductionLineId == productionLineId
                && requirement.ShiftId == shiftId
                && (excludingId == null || requirement.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<SkillCoverageRequirement> ApplyParentFilter(
        IQueryable<SkillCoverageRequirement> query,
        Guid? parentId) =>
        parentId is { } skillId ? query.Where(requirement => requirement.SkillId == skillId) : query;
}
