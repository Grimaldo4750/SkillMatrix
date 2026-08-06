using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetDocumentTypesQuery" />.</summary>
public sealed class GetDocumentTypesValidation : AbstractValidator<GetDocumentTypesQuery>
{
    /// <summary>Creates the rules for listing document types.</summary>
    public GetDocumentTypesValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
