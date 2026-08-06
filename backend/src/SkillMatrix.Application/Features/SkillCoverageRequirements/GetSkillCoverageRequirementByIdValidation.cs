using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Validates <see cref="GetSkillCoverageRequirementByIdQuery" />.</summary>
public sealed class GetSkillCoverageRequirementByIdValidation
    : AbstractValidator<GetSkillCoverageRequirementByIdQuery>
{
    /// <summary>Creates the rules for reading one coverage requirement.</summary>
    public GetSkillCoverageRequirementByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
