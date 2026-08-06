using FluentValidation;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Validates the structure of an <see cref="UpdateThematicAreaCommand" />.</summary>
public sealed class UpdateThematicAreaValidation : AbstractValidator<UpdateThematicAreaCommand>
{
    /// <summary>Creates the structural rules for updating the English label of a thematic area.</summary>
    public UpdateThematicAreaValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.EnglishLabel).MaximumLength(200)
            .WithMessage("validation.thematicArea.englishLabel.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
