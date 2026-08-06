using FluentValidation;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Validates the structure of a <see cref="DeactivateSkillCommand" />.</summary>
public sealed class DeactivateSkillValidation : AbstractValidator<DeactivateSkillCommand>
{
    /// <summary>Creates the structural rules for deactivating a skill.</summary>
    public DeactivateSkillValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
