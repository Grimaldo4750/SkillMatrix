using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Validates the paging and sort arguments of <see cref="GetSkillCoverageRequirementsQuery" />.</summary>
public sealed class GetSkillCoverageRequirementsValidation : AbstractValidator<GetSkillCoverageRequirementsQuery>
{
    /// <summary>Creates the rules for listing the coverage requirements of a skill.</summary>
    public GetSkillCoverageRequirementsValidation()
    {
        RuleFor(query => query.SkillId).NotEmpty().WithMessage("validation.catalog.parentId.required");
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
