using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>
/// Validates the structure of a <see cref="CreateAwarenessTopicCommand" />: when the topic does
/// not apply to all employees, at least one job position is required and every referenced
/// position must exist.
/// </summary>
public sealed class CreateAwarenessTopicValidation : AbstractValidator<CreateAwarenessTopicCommand>
{
    /// <summary>Creates the structural rules for a new awareness topic.</summary>
    /// <param name="jobPositions">Used to confirm every referenced job position exists.</param>
    public CreateAwarenessTopicValidation(IJobPositionRepository jobPositions)
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.awarenessTopic.code.required")
            .MaximumLength(32).WithMessage("validation.awarenessTopic.code.maxLength");

        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.awarenessTopic.name.required")
            .MaximumLength(200).WithMessage("validation.awarenessTopic.name.maxLength");

        RuleFor(command => command.Description).MaximumLength(1000)
            .WithMessage("validation.awarenessTopic.description.maxLength");

        RuleFor(command => command.JobPositionIds)
            .Must(ids => ids.Count > 0)
            .When(command => !command.AppliesToAllEmployees)
            .WithMessage("validation.awarenessTopic.jobPositionIds.requiredWhenNotAppliesToAll");

        RuleForEach(command => command.JobPositionIds)
            .MustAsync((id, cancellationToken) => jobPositions.ExistsAsync(id, cancellationToken))
            .When(command => !command.AppliesToAllEmployees)
            .WithMessage("validation.awarenessTopic.jobPositionIds.notFound");
    }
}
