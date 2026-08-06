using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Lists the levels of a job position for the requested page.</summary>
public sealed class GetJobPositionLevelsHandler
    : IQueryHandler<GetJobPositionLevelsQuery, PagedPayload<JobPositionLevelResult>>
{
    private readonly IJobPositionLevelRepository levels;

    /// <summary>Creates the handler over the job position level repository.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    public GetJobPositionLevelsHandler(IJobPositionLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<JobPositionLevelResult>> Handle(
        GetJobPositionLevelsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex, query.PageSize, query.Search, query.IsActive,
            query.JobPositionId, CatalogSortFields.Parse(query.SortBy), query.SortDescending);

        var page = await levels.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<JobPositionLevelResult>(
            page.Items.Adapt<List<JobPositionLevelResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
