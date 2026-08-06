using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Validates the structure of a <see cref="DeleteJobPositionCommand" />.</summary>
public sealed class DeleteJobPositionValidation : AbstractValidator<DeleteJobPositionCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a job position.</summary>
    public DeleteJobPositionValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
