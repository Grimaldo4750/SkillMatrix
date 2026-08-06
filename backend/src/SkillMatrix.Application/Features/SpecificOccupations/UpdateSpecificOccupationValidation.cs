using FluentValidation;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Validates the structure of an <see cref="UpdateSpecificOccupationCommand" />.</summary>
public sealed class UpdateSpecificOccupationValidation : AbstractValidator<UpdateSpecificOccupationCommand>
{
    /// <summary>Creates the structural rules for updating the English label of a specific occupation.</summary>
    public UpdateSpecificOccupationValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.EnglishLabel).MaximumLength(200)
            .WithMessage("validation.specificOccupation.englishLabel.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
