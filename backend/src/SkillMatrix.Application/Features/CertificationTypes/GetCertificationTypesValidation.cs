using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetCertificationTypesQuery" />.</summary>
public sealed class GetCertificationTypesValidation : AbstractValidator<GetCertificationTypesQuery>
{
    /// <summary>Creates the rules for listing certification types.</summary>
    public GetCertificationTypesValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
