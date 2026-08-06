using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Validates the structure of an <see cref="UpdateShiftCommand" />.</summary>
public sealed class UpdateShiftValidation : AbstractValidator<UpdateShiftCommand>
{
    /// <summary>Creates the structural rules for replacing a shift.</summary>
    /// <param name="plants">Used to confirm the referenced plant exists.</param>
    public UpdateShiftValidation(IPlantRepository plants)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.shift.code.required").MaximumLength(32).WithMessage("validation.shift.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.shift.name.required").MaximumLength(200).WithMessage("validation.shift.name.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.PlantId)
            .NotEmpty().WithMessage("validation.shift.plantId.required")
            .MustAsync((plantId, cancellationToken) => plants.ExistsAsync(plantId, cancellationToken))
            .WithMessage("validation.shift.plantId.notFound");
    }
}
