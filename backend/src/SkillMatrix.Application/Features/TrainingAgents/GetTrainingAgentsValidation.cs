using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Validates the paging, search, and sort arguments of <see cref="GetTrainingAgentsQuery" />.</summary>
public sealed class GetTrainingAgentsValidation : AbstractValidator<GetTrainingAgentsQuery>
{
    /// <summary>Creates the rules for listing training agents.</summary>
    public GetTrainingAgentsValidation()
    {
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
