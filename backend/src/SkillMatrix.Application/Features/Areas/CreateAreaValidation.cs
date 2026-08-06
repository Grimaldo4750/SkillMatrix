using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>
/// Validates the structure of a <see cref="CreateAreaCommand" />, including that the referenced
/// plant exists. A dangling parent reference is a field-level validation failure, not a 404 on
/// the area being created.
/// </summary>
public sealed class CreateAreaValidation : AbstractValidator<CreateAreaCommand>
{
    /// <summary>Creates the structural rules for a new area.</summary>
    /// <param name="plants">Used to confirm the referenced plant exists.</param>
    public CreateAreaValidation(IPlantRepository plants)
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.area.code.required").MaximumLength(32).WithMessage("validation.area.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.area.name.required").MaximumLength(200).WithMessage("validation.area.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.area.description.maxLength");

        RuleFor(command => command.PlantId)
            .NotEmpty().WithMessage("validation.area.plantId.required")
            .MustAsync((plantId, cancellationToken) => plants.ExistsAsync(plantId, cancellationToken))
            .WithMessage("validation.area.plantId.notFound");
    }
}
