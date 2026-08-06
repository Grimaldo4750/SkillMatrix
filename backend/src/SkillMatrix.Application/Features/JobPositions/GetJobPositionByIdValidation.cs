using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Validates <see cref="GetJobPositionByIdQuery" />.</summary>
public sealed class GetJobPositionByIdValidation : AbstractValidator<GetJobPositionByIdQuery>
{
    /// <summary>Creates the rules for reading one job position.</summary>
    public GetJobPositionByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
