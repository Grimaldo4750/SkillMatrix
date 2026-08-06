using FluentValidation;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Validates the structure of an <see cref="UpdateSkillCommand" />.</summary>
public sealed class UpdateSkillValidation : AbstractValidator<UpdateSkillCommand>
{
    /// <summary>Creates the structural rules for replacing a skill.</summary>
    /// <param name="skillCategories">Used to confirm the referenced category exists.</param>
    public UpdateSkillValidation(ISkillCategoryRepository skillCategories)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.skill.code.required").MaximumLength(32).WithMessage("validation.skill.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.skill.name.required").MaximumLength(200).WithMessage("validation.skill.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.skill.description.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.SkillCategoryId)
            .NotEmpty().WithMessage("validation.skill.skillCategoryId.required")
            .MustAsync((id, cancellationToken) => skillCategories.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skill.skillCategoryId.notFound");

        RuleFor(command => command.ValidityMonths)
            .Must(months => months is > 0)
            .When(command => command.Expires)
            .WithMessage("validation.skill.validityMonths.requiredWhenExpires");

        RuleFor(command => command.ValidityMonths)
            .Must(months => months is null)
            .When(command => !command.Expires)
            .WithMessage("validation.skill.validityMonths.mustBeNullWhenNotExpiring");
    }
}
