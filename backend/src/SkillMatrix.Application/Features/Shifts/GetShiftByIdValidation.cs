using FluentValidation;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Validates <see cref="GetShiftByIdQuery" />.</summary>
public sealed class GetShiftByIdValidation : AbstractValidator<GetShiftByIdQuery>
{
    /// <summary>Creates the rules for reading one shift.</summary>
    public GetShiftByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
