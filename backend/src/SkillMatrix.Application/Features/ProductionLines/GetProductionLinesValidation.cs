using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetProductionLinesQuery" />.</summary>
public sealed class GetProductionLinesValidation : AbstractValidator<GetProductionLinesQuery>
{
    /// <summary>Creates the rules for listing production lines.</summary>
    public GetProductionLinesValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
