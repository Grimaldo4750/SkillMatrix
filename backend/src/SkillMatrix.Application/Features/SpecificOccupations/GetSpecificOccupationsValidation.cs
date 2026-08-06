using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Validates the paging and sort arguments of <see cref="GetSpecificOccupationsQuery" />.</summary>
public sealed class GetSpecificOccupationsValidation : AbstractValidator<GetSpecificOccupationsQuery>
{
    /// <summary>Creates the rules for listing official specific occupations.</summary>
    public GetSpecificOccupationsValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
