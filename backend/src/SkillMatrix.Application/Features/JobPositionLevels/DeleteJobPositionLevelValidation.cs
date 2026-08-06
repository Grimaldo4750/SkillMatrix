using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Validates the structure of a <see cref="DeleteJobPositionLevelCommand" />.</summary>
public sealed class DeleteJobPositionLevelValidation : AbstractValidator<DeleteJobPositionLevelCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a job position level.</summary>
    public DeleteJobPositionLevelValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
