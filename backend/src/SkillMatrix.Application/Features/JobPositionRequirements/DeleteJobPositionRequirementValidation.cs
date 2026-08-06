using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Validates the structure of a <see cref="DeleteJobPositionRequirementCommand" />.</summary>
public sealed class DeleteJobPositionRequirementValidation : AbstractValidator<DeleteJobPositionRequirementCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a job position requirement.</summary>
    public DeleteJobPositionRequirementValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
