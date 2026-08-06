using FluentValidation;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Validates the structure of an <see cref="UpdatePlantCommand" />.</summary>
public sealed class UpdatePlantValidation : AbstractValidator<UpdatePlantCommand>
{
    /// <summary>Creates the structural rules for replacing a work centre.</summary>
    public UpdatePlantValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.plant.code.required").MaximumLength(32).WithMessage("validation.plant.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.plant.name.required").MaximumLength(200).WithMessage("validation.plant.name.maxLength");
        RuleFor(command => command.LegalName).NotEmpty().WithMessage("validation.plant.legalName.required").MaximumLength(200).WithMessage("validation.plant.legalName.maxLength");
        RuleFor(command => command.Address).NotEmpty().WithMessage("validation.plant.address.required").MaximumLength(500).WithMessage("validation.plant.address.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.Rfc)
            .NotEmpty().WithMessage("validation.plant.rfc.required")
            .Must(value => Rfc.TryCreate(value, out var rfc) && rfc.IsLegalEntity)
            .WithMessage("validation.plant.rfc.invalidStructure");

        RuleFor(command => command.TimeZoneId)
            .NotEmpty().WithMessage("validation.plant.timeZoneId.required")
            .Must(BeAKnownTimeZone)
            .WithMessage("validation.plant.timeZoneId.unknown");
    }

    private static bool BeAKnownTimeZone(string value) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(value, out _);
}
