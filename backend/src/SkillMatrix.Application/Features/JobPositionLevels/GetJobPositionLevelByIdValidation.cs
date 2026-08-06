using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Validates <see cref="GetJobPositionLevelByIdQuery" />.</summary>
public sealed class GetJobPositionLevelByIdValidation : AbstractValidator<GetJobPositionLevelByIdQuery>
{
    /// <summary>Creates the rules for reading one job position level.</summary>
    public GetJobPositionLevelByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
