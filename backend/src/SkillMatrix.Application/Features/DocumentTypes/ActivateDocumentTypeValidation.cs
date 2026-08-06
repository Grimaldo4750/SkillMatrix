using FluentValidation;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates the structure of an <see cref="ActivateDocumentTypeCommand" />.</summary>
public sealed class ActivateDocumentTypeValidation : AbstractValidator<ActivateDocumentTypeCommand>
{
    /// <summary>Creates the structural rules for reactivating a document type.</summary>
    public ActivateDocumentTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
