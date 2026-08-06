using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Validates the structure of an <see cref="UpdateJobPositionLevelCommand" />.</summary>
public sealed class UpdateJobPositionLevelValidation : AbstractValidator<UpdateJobPositionLevelCommand>
{
    /// <summary>Creates the structural rules for replacing a job position level.</summary>
    /// <param name="jobPositions">Used to confirm the referenced job position exists.</param>
    public UpdateJobPositionLevelValidation(IJobPositionRepository jobPositions)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.jobPositionLevel.code.required").MaximumLength(32).WithMessage("validation.jobPositionLevel.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.jobPositionLevel.name.required").MaximumLength(200).WithMessage("validation.jobPositionLevel.name.maxLength");
        RuleFor(command => command.Ordinal).GreaterThan(0).WithMessage("validation.jobPositionLevel.ordinal.mustBePositive");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.JobPositionId)
            .NotEmpty().WithMessage("validation.jobPositionLevel.jobPositionId.required")
            .MustAsync((jobPositionId, cancellationToken) => jobPositions.ExistsAsync(jobPositionId, cancellationToken))
            .WithMessage("validation.jobPositionLevel.jobPositionId.notFound");
    }
}
