using FluentValidation;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Validates the structure of a <see cref="DeleteSkillCommand" />.</summary>
public sealed class DeleteSkillValidation : AbstractValidator<DeleteSkillCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a skill.</summary>
    public DeleteSkillValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
