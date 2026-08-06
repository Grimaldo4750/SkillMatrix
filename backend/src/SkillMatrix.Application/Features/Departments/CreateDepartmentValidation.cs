using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Validates the structure of a <see cref="CreateDepartmentCommand" />.</summary>
public sealed class CreateDepartmentValidation : AbstractValidator<CreateDepartmentCommand>
{
    /// <summary>Creates the structural rules for a new department.</summary>
    /// <param name="areas">Used to confirm the referenced area exists.</param>
    public CreateDepartmentValidation(IAreaRepository areas)
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.department.code.required").MaximumLength(32).WithMessage("validation.department.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.department.name.required").MaximumLength(200).WithMessage("validation.department.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.department.description.maxLength");

        RuleFor(command => command.AreaId)
            .NotEmpty().WithMessage("validation.department.areaId.required")
            .MustAsync((areaId, cancellationToken) => areas.ExistsAsync(areaId, cancellationToken))
            .WithMessage("validation.department.areaId.notFound");
    }
}
