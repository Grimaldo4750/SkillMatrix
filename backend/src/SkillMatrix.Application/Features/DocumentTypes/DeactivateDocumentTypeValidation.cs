using FluentValidation;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates the structure of a <see cref="DeactivateDocumentTypeCommand" />.</summary>
public sealed class DeactivateDocumentTypeValidation : AbstractValidator<DeactivateDocumentTypeCommand>
{
    /// <summary>Creates the structural rules for deactivating a document type.</summary>
    public DeactivateDocumentTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
