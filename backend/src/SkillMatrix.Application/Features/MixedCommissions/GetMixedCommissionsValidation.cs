using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Validates the paging and sort arguments of <see cref="GetMixedCommissionsQuery" />.</summary>
public sealed class GetMixedCommissionsValidation : AbstractValidator<GetMixedCommissionsQuery>
{
    /// <summary>Creates the rules for listing mixed commissions.</summary>
    public GetMixedCommissionsValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
