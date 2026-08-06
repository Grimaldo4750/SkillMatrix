using FluentValidation;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Validates the structure of a <see cref="DeleteAwarenessTopicCommand" />.</summary>
public sealed class DeleteAwarenessTopicValidation : AbstractValidator<DeleteAwarenessTopicCommand>
{
    /// <summary>Creates the structural rules for hard-deleting an awareness topic.</summary>
    public DeleteAwarenessTopicValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
