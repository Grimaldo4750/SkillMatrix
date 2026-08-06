using FluentValidation;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Validates the structure of a <see cref="DeleteShiftCommand" />.</summary>
public sealed class DeleteShiftValidation : AbstractValidator<DeleteShiftCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a shift.</summary>
    public DeleteShiftValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
