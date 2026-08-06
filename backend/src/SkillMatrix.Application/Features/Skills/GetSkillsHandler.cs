using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Lists skills for the requested page.</summary>
public sealed class GetSkillsHandler : IQueryHandler<GetSkillsQuery, PagedPayload<SkillResult>>
{
    private readonly ISkillRepository skills;

    /// <summary>Creates the handler over the skill repository.</summary>
    /// <param name="skills">Data access for skills.</param>
    public GetSkillsHandler(ISkillRepository skills) => this.skills = skills;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<SkillResult>> Handle(GetSkillsQuery query, CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            query.SkillCategoryId,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await skills.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<SkillResult>(
            page.Items.Adapt<List<SkillResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
