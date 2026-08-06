using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Persistence.Repositories.Risk;

/// <summary>
/// Data access for the probability scale. The five rows are seeded once; this repository
/// exposes only read and update, matching the operations the API allows.
/// </summary>
public sealed class RiskProbabilityLevelRepository : Repository<RiskProbabilityLevel>, IRiskProbabilityLevelRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public RiskProbabilityLevelRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiskProbabilityLevel>> GetScaleAsync(CancellationToken cancellationToken) =>
        await Set.AsNoTracking().OrderBy(level => level.Value).ToListAsync(cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<RiskProbabilityLevel> Sort(
        IQueryable<RiskProbabilityLevel> query,
        CatalogQuery criteria) =>
        query.OrderBy(level => level.Value);
}
