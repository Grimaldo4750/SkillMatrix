using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Validates the structure of an <see cref="UpdateJobPositionRequirementCommand" />.</summary>
public sealed class UpdateJobPositionRequirementValidation : AbstractValidator<UpdateJobPositionRequirementCommand>
{
    /// <summary>Creates the structural rules for replacing a job position requirement.</summary>
    /// <param name="jobPositionLevels">Used to confirm the referenced level exists.</param>
    /// <param name="skills">Used to confirm the referenced skill exists and is active.</param>
    public UpdateJobPositionRequirementValidation(
        IJobPositionLevelRepository jobPositionLevels,
        ISkillRepository skills)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.JobPositionLevelId)
            .NotEmpty().WithMessage("validation.jobPositionRequirement.jobPositionLevelId.required")
            .MustAsync((id, cancellationToken) => jobPositionLevels.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.jobPositionRequirement.jobPositionLevelId.notFound");

        RuleFor(command => command.SkillId)
            .NotEmpty().WithMessage("validation.jobPositionRequirement.skillId.required")
            .MustAsync(async (id, cancellationToken) => await skills.GetByIdAsync(id, cancellationToken) is { IsActive: true })
            .WithMessage("validation.jobPositionRequirement.skillId.notFoundOrInactive");

        RuleFor(command => command.MinimumProficiency)
            .Must(ProficiencyLevels.IsKnown)
            .WithMessage("validation.jobPositionRequirement.minimumProficiency.unknown");
    }
}
