using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for internal levels of a job position. Code is unique within its job position.</summary>
public sealed class JobPositionLevelRepository : CatalogRepositoryBase<JobPositionLevel>, IJobPositionLevelRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public JobPositionLevelRepository(SkillMatrixDbContext context)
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
            level => level.Code == code
                && level.JobPositionId == scopeId
                && (excludingId == null || level.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> OrdinalExistsAsync(
        int ordinal,
        Guid jobPositionId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            level => level.Ordinal == ordinal
                && level.JobPositionId == jobPositionId
                && (excludingId == null || level.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<JobPositionLevel> ApplyParentFilter(IQueryable<JobPositionLevel> query, Guid? parentId) =>
        parentId is { } jobPositionId ? query.Where(level => level.JobPositionId == jobPositionId) : query;

    /// <inheritdoc />
    protected override IQueryable<JobPositionLevel> ApplySearch(IQueryable<JobPositionLevel> query, string search) =>
        query.Where(level => level.Name.Contains(search) || level.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<JobPositionLevel> Sort(IQueryable<JobPositionLevel> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(level => level.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(level => level.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(level => level.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(level => level.CreatedOn),
            (_, false) => query.OrderBy(level => level.Ordinal),
            (_, true) => query.OrderByDescending(level => level.Ordinal),
        };
}
