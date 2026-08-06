using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>Data access for awareness topics. Code is unique across all topics.</summary>
public sealed class AwarenessTopicRepository : CatalogRepositoryBase<AwarenessTopic>, IAwarenessTopicRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public AwarenessTopicRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<AwarenessTopic?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Set.Include(topic => topic.JobPositions).FirstOrDefaultAsync(topic => topic.Id == id, cancellationToken);

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            topic => topic.Code == code && (excludingId == null || topic.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<AwarenessTopic> Filter(IQueryable<AwarenessTopic> query, CatalogQuery criteria) =>
        base.Filter(query, criteria).Include(topic => topic.JobPositions);

    /// <inheritdoc />
    protected override IQueryable<AwarenessTopic> ApplySearch(IQueryable<AwarenessTopic> query, string search) =>
        query.Where(topic => topic.Name.Contains(search) || topic.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<AwarenessTopic> Sort(IQueryable<AwarenessTopic> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(topic => topic.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(topic => topic.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(topic => topic.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(topic => topic.CreatedOn),
            (_, false) => query.OrderBy(topic => topic.Name),
            (_, true) => query.OrderByDescending(topic => topic.Name),
        };
}
