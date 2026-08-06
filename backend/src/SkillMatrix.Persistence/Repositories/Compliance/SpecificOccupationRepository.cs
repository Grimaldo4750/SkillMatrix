using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Persistence.Repositories.Compliance;

/// <summary>
/// Data access for the official specific-occupation catalog, following the same seeded and
/// non-insertable rule as the thematic-area catalog.
/// </summary>
public sealed class SpecificOccupationRepository : Repository<SpecificOccupation>, ISpecificOccupationRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public SpecificOccupationRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    protected override IQueryable<SpecificOccupation> ApplySearch(IQueryable<SpecificOccupation> query, string search) =>
        query.Where(occupation => occupation.OfficialName.Contains(search) || occupation.OfficialCode.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<SpecificOccupation> Sort(IQueryable<SpecificOccupation> query, CatalogQuery criteria) =>
        query.OrderBy(occupation => occupation.OfficialCode);
}
