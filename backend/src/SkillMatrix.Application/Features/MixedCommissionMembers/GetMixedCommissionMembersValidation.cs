using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Validates the paging and sort arguments of <see cref="GetMixedCommissionMembersQuery" />.</summary>
public sealed class GetMixedCommissionMembersValidation : AbstractValidator<GetMixedCommissionMembersQuery>
{
    /// <summary>Creates the rules for listing the members of a mixed commission.</summary>
    public GetMixedCommissionMembersValidation()
    {
        RuleFor(query => query.MixedCommissionId).NotEmpty().WithMessage("validation.catalog.parentId.required");
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
