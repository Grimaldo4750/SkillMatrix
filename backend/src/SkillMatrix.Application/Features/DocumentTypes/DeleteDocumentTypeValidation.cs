using FluentValidation;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates the structure of a <see cref="DeleteDocumentTypeCommand" />.</summary>
public sealed class DeleteDocumentTypeValidation : AbstractValidator<DeleteDocumentTypeCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a document type.</summary>
    public DeleteDocumentTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
