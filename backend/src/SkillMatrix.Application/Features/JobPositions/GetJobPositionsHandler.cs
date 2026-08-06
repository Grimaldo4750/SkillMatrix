using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Lists job positions for the requested page.</summary>
public sealed class GetJobPositionsHandler : IQueryHandler<GetJobPositionsQuery, PagedPayload<JobPositionResult>>
{
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the job position repository.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    public GetJobPositionsHandler(IJobPositionRepository jobPositions) => this.jobPositions = jobPositions;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<JobPositionResult>> Handle(
        GetJobPositionsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex, query.PageSize, query.Search, query.IsActive,
            query.DepartmentId, CatalogSortFields.Parse(query.SortBy), query.SortDescending);

        var page = await jobPositions.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<JobPositionResult>(
            page.Items.Adapt<List<JobPositionResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
