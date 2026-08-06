using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Persistence.Repositories.Compliance;

/// <summary>
/// Data access for the official thematic-area catalog. The catalog is seeded, so this
/// repository never inserts a row; it inherits <see cref="Repository{TEntity}.Update" /> to
/// satisfy the interface, but the handler only ever changes the English label.
/// </summary>
public sealed class ThematicAreaRepository : Repository<ThematicArea>, IThematicAreaRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public ThematicAreaRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    protected override IQueryable<ThematicArea> ApplySearch(IQueryable<ThematicArea> query, string search) =>
        query.Where(area => area.OfficialName.Contains(search) || area.OfficialCode.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<ThematicArea> Sort(IQueryable<ThematicArea> query, CatalogQuery criteria) =>
        query.OrderBy(area => area.OfficialCode);
}
