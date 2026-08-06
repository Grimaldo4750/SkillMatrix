using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Persistence.Repositories.Risk;

/// <summary>
/// Data access for the score bands of the risk matrix. The set is only ever replaced as a
/// whole, so <see cref="ReplaceSet" /> stages a remove of every existing band alongside an add
/// of every replacement band in one call.
/// </summary>
public sealed class RiskThresholdRepository : Repository<RiskThreshold>, IRiskThresholdRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public RiskThresholdRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiskThreshold>> GetSetAsync(CancellationToken cancellationToken) =>
        await Set.AsNoTracking().OrderBy(threshold => threshold.MinimumScore).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public void ReplaceSet(IReadOnlyList<RiskThreshold> existing, IReadOnlyList<RiskThreshold> replacement)
    {
        Set.RemoveRange(existing);
        Set.AddRange(replacement);
    }

    /// <inheritdoc />
    protected override IQueryable<RiskThreshold> Sort(IQueryable<RiskThreshold> query, CatalogQuery criteria) =>
        query.OrderBy(threshold => threshold.MinimumScore);
}
