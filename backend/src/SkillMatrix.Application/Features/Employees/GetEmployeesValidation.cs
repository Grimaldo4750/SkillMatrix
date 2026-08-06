using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetEmployeesQuery" />.</summary>
public sealed class GetEmployeesValidation : AbstractValidator<GetEmployeesQuery>
{
    /// <summary>Creates the rules for listing employees.</summary>
    public GetEmployeesValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
