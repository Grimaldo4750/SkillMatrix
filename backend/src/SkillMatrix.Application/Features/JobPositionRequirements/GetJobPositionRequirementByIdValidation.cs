using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Validates <see cref="GetJobPositionRequirementByIdQuery" />.</summary>
public sealed class GetJobPositionRequirementByIdValidation : AbstractValidator<GetJobPositionRequirementByIdQuery>
{
    /// <summary>Creates the rules for reading one job position requirement.</summary>
    public GetJobPositionRequirementByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
