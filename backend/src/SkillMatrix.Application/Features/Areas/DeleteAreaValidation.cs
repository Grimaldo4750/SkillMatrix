using FluentValidation;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Validates the structure of a <see cref="DeleteAreaCommand" />.</summary>
public sealed class DeleteAreaValidation : AbstractValidator<DeleteAreaCommand>
{
    /// <summary>Creates the structural rules for hard-deleting an area.</summary>
    public DeleteAreaValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
