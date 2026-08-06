using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Lists the coverage requirements of a skill for the requested page.</summary>
public sealed class GetSkillCoverageRequirementsHandler
    : IQueryHandler<GetSkillCoverageRequirementsQuery, PagedPayload<SkillCoverageRequirementResult>>
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements;

    /// <summary>Creates the handler over the coverage requirement repository.</summary>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    public GetSkillCoverageRequirementsHandler(ISkillCoverageRequirementRepository coverageRequirements) =>
        this.coverageRequirements = coverageRequirements;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<SkillCoverageRequirementResult>> Handle(
        GetSkillCoverageRequirementsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            query.SkillId,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await coverageRequirements.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<SkillCoverageRequirementResult>(
            page.Items.Adapt<List<SkillCoverageRequirementResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
