using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetDepartmentsQuery" />.</summary>
public sealed class GetDepartmentsValidation : AbstractValidator<GetDepartmentsQuery>
{
    /// <summary>Creates the rules for listing departments.</summary>
    public GetDepartmentsValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
