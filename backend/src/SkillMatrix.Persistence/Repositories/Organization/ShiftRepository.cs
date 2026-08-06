using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for shifts operated at a work centre. Code is unique within its plant.</summary>
public sealed class ShiftRepository : CatalogRepositoryBase<Shift>, IShiftRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public ShiftRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            shift => shift.Code == code
                && shift.PlantId == scopeId
                && (excludingId == null || shift.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Shift> ApplyParentFilter(IQueryable<Shift> query, Guid? parentId) =>
        parentId is { } plantId ? query.Where(shift => shift.PlantId == plantId) : query;

    /// <inheritdoc />
    protected override IQueryable<Shift> ApplySearch(IQueryable<Shift> query, string search) =>
        query.Where(shift => shift.Name.Contains(search) || shift.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Shift> Sort(IQueryable<Shift> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(shift => shift.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(shift => shift.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(shift => shift.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(shift => shift.CreatedOn),
            (_, false) => query.OrderBy(shift => shift.Name),
            (_, true) => query.OrderByDescending(shift => shift.Name),
        };
}
