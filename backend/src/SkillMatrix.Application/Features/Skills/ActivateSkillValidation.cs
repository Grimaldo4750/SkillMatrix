using FluentValidation;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Validates the structure of an <see cref="ActivateSkillCommand" />.</summary>
public sealed class ActivateSkillValidation : AbstractValidator<ActivateSkillCommand>
{
    /// <summary>Creates the structural rules for reactivating a skill.</summary>
    public ActivateSkillValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
