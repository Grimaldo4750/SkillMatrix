using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetSkillCategoriesQuery" />.</summary>
public sealed class GetSkillCategoriesValidation : AbstractValidator<GetSkillCategoriesQuery>
{
    /// <summary>Creates the rules for listing skill categories.</summary>
    public GetSkillCategoriesValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
