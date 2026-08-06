using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Lists skill categories for the requested page.</summary>
public sealed class GetSkillCategoriesHandler
    : IQueryHandler<GetSkillCategoriesQuery, PagedPayload<SkillCategoryResult>>
{
    private readonly ISkillCategoryRepository categories;

    /// <summary>Creates the handler over the skill category repository.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    public GetSkillCategoriesHandler(ISkillCategoryRepository categories) => this.categories = categories;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<SkillCategoryResult>> Handle(
        GetSkillCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            ParentId: null,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await categories.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<SkillCategoryResult>(
            page.Items.Adapt<List<SkillCategoryResult>>(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }
}
