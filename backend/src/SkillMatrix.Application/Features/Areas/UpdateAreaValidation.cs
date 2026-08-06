using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Validates the structure of an <see cref="UpdateAreaCommand" />.</summary>
public sealed class UpdateAreaValidation : AbstractValidator<UpdateAreaCommand>
{
    /// <summary>Creates the structural rules for replacing an area.</summary>
    /// <param name="plants">Used to confirm the referenced plant exists.</param>
    public UpdateAreaValidation(IPlantRepository plants)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.area.code.required").MaximumLength(32).WithMessage("validation.area.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.area.name.required").MaximumLength(200).WithMessage("validation.area.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.area.description.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.PlantId)
            .NotEmpty().WithMessage("validation.area.plantId.required")
            .MustAsync((plantId, cancellationToken) => plants.ExistsAsync(plantId, cancellationToken))
            .WithMessage("validation.area.plantId.notFound");
    }
}
