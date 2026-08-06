using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Validates the structure of a <see cref="CreateMixedCommissionCommand" />.</summary>
public sealed class CreateMixedCommissionValidation : AbstractValidator<CreateMixedCommissionCommand>
{
    /// <summary>Creates the structural rules for constituting a new mixed commission.</summary>
    /// <param name="plants">Used to confirm the referenced plant exists.</param>
    public CreateMixedCommissionValidation(IPlantRepository plants)
    {
        RuleFor(command => command.PlantId)
            .NotEmpty().WithMessage("validation.mixedCommission.plantId.required")
            .MustAsync((id, cancellationToken) => plants.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.mixedCommission.plantId.notFound");

        RuleFor(command => command.EstablishedOn).NotEmpty()
            .WithMessage("validation.mixedCommission.establishedOn.required");

        RuleFor(command => command.RegistrationIdentifier).MaximumLength(64)
            .WithMessage("validation.mixedCommission.registrationIdentifier.maxLength");

        RuleFor(command => command.ValidFrom).NotEmpty()
            .WithMessage("validation.mixedCommission.validFrom.required");

        RuleFor(command => command.ValidTo)
            .NotEmpty().WithMessage("validation.mixedCommission.validTo.required")
            .Must((command, validTo) => validTo >= command.ValidFrom)
            .WithMessage("validation.mixedCommission.validTo.beforeValidFrom");
    }
}
