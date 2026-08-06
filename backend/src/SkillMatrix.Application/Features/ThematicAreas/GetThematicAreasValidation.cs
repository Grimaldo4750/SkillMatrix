using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Validates the paging and sort arguments of <see cref="GetThematicAreasQuery" />.</summary>
public sealed class GetThematicAreasValidation : AbstractValidator<GetThematicAreasQuery>
{
    /// <summary>Creates the rules for listing official thematic areas.</summary>
    public GetThematicAreasValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
