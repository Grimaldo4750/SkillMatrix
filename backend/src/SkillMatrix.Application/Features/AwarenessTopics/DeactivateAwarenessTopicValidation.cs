using FluentValidation;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Validates the structure of a <see cref="DeactivateAwarenessTopicCommand" />.</summary>
public sealed class DeactivateAwarenessTopicValidation : AbstractValidator<DeactivateAwarenessTopicCommand>
{
    /// <summary>Creates the structural rules for deactivating an awareness topic.</summary>
    public DeactivateAwarenessTopicValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
