using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Validates the structure of a <see cref="CreateProductionLineCommand" />.</summary>
public sealed class CreateProductionLineValidation : AbstractValidator<CreateProductionLineCommand>
{
    /// <summary>Creates the structural rules for a new production line.</summary>
    /// <param name="departments">Used to confirm the referenced department exists.</param>
    public CreateProductionLineValidation(IDepartmentRepository departments)
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.productionLine.code.required").MaximumLength(32).WithMessage("validation.productionLine.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.productionLine.name.required").MaximumLength(200).WithMessage("validation.productionLine.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.productionLine.description.maxLength");

        RuleFor(command => command.DepartmentId)
            .NotEmpty().WithMessage("validation.productionLine.departmentId.required")
            .MustAsync((departmentId, cancellationToken) => departments.ExistsAsync(departmentId, cancellationToken))
            .WithMessage("validation.productionLine.departmentId.notFound");
    }
}
