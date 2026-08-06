using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Validates the paging and sort arguments of <see cref="GetJobPositionRequirementsQuery" />.</summary>
public sealed class GetJobPositionRequirementsValidation : AbstractValidator<GetJobPositionRequirementsQuery>
{
    /// <summary>Creates the rules for listing a job position level's requirement profile.</summary>
    public GetJobPositionRequirementsValidation()
    {
        RuleFor(query => query.JobPositionLevelId).NotEmpty().WithMessage("validation.catalog.parentId.required");
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
