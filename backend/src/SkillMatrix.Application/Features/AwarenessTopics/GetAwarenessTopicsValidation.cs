using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetAwarenessTopicsQuery" />.</summary>
public sealed class GetAwarenessTopicsValidation : AbstractValidator<GetAwarenessTopicsQuery>
{
    /// <summary>Creates the rules for listing awareness topics.</summary>
    public GetAwarenessTopicsValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
