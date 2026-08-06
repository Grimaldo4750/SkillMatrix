using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Persistence.Repositories.Risk;

/// <summary>Data access for the impact scale, following the same fixed-size rule as probability.</summary>
public sealed class RiskImpactLevelRepository : Repository<RiskImpactLevel>, IRiskImpactLevelRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public RiskImpactLevelRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiskImpactLevel>> GetScaleAsync(CancellationToken cancellationToken) =>
        await Set.AsNoTracking().OrderBy(level => level.Value).ToListAsync(cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<RiskImpactLevel> Sort(IQueryable<RiskImpactLevel> query, CatalogQuery criteria) =>
        query.OrderBy(level => level.Value);
}
