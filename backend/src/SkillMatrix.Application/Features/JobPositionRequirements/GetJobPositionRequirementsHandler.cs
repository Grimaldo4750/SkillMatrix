using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Lists the requirement profile of a job position level for the requested page.</summary>
public sealed class GetJobPositionRequirementsHandler
    : IQueryHandler<GetJobPositionRequirementsQuery, PagedPayload<JobPositionRequirementResult>>
{
    private readonly IJobPositionRequirementRepository requirements;

    /// <summary>Creates the handler over the job position requirement repository.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    public GetJobPositionRequirementsHandler(IJobPositionRequirementRepository requirements) =>
        this.requirements = requirements;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<JobPositionRequirementResult>> Handle(
        GetJobPositionRequirementsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            query.JobPositionLevelId,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await requirements.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<JobPositionRequirementResult>(
            page.Items.Adapt<List<JobPositionRequirementResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
