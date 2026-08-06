using FluentValidation;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Validates the structure of an <see cref="ActivateAwarenessTopicCommand" />.</summary>
public sealed class ActivateAwarenessTopicValidation : AbstractValidator<ActivateAwarenessTopicCommand>
{
    /// <summary>Creates the structural rules for reactivating an awareness topic.</summary>
    public ActivateAwarenessTopicValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
