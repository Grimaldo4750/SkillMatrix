using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetJobPositionLevelsQuery" />.</summary>
public sealed class GetJobPositionLevelsValidation : AbstractValidator<GetJobPositionLevelsQuery>
{
    /// <summary>Creates the rules for listing job position levels.</summary>
    public GetJobPositionLevelsValidation()
    {
        RuleFor(query => query.JobPositionId).NotEmpty().WithMessage("validation.catalog.parentId.required");
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
