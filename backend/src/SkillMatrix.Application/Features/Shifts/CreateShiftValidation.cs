using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Validates the structure of a <see cref="CreateShiftCommand" />.</summary>
public sealed class CreateShiftValidation : AbstractValidator<CreateShiftCommand>
{
    /// <summary>Creates the structural rules for a new shift.</summary>
    /// <param name="plants">Used to confirm the referenced plant exists.</param>
    public CreateShiftValidation(IPlantRepository plants)
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.shift.code.required").MaximumLength(32).WithMessage("validation.shift.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.shift.name.required").MaximumLength(200).WithMessage("validation.shift.name.maxLength");

        RuleFor(command => command.PlantId)
            .NotEmpty().WithMessage("validation.shift.plantId.required")
            .MustAsync((plantId, cancellationToken) => plants.ExistsAsync(plantId, cancellationToken))
            .WithMessage("validation.shift.plantId.notFound");
    }
}
