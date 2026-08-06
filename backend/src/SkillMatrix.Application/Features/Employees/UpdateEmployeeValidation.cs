using FluentValidation;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates the structure of an <see cref="UpdateEmployeeCommand" />.</summary>
public sealed class UpdateEmployeeValidation : AbstractValidator<UpdateEmployeeCommand>
{
    /// <summary>Creates the structural rules for replacing a worker's writable fields.</summary>
    /// <param name="jobPositionLevels">Used to confirm the referenced level exists.</param>
    /// <param name="productionLines">Used to confirm the referenced production line exists.</param>
    /// <param name="shifts">Used to confirm the referenced shift exists.</param>
    /// <param name="clock">Source of the current date, used to check birth date.</param>
    public UpdateEmployeeValidation(
        IJobPositionLevelRepository jobPositionLevels,
        IProductionLineRepository productionLines,
        IShiftRepository shifts,
        IClock clock)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.EmployeeNumber).NotEmpty().WithMessage("validation.employee.employeeNumber.required").MaximumLength(32).WithMessage("validation.employee.employeeNumber.maxLength");
        RuleFor(command => command.FirstName).NotEmpty().WithMessage("validation.employee.firstName.required").MaximumLength(200).WithMessage("validation.employee.firstName.maxLength");
        RuleFor(command => command.PaternalSurname).NotEmpty().WithMessage("validation.employee.paternalSurname.required").MaximumLength(200).WithMessage("validation.employee.paternalSurname.maxLength");
        RuleFor(command => command.MaternalSurname).MaximumLength(200).WithMessage("validation.employee.maternalSurname.maxLength");
        RuleFor(command => command.CorporateEmail).EmailAddress().WithMessage("validation.employee.corporateEmail.invalidFormat")
            .MaximumLength(200).WithMessage("validation.employee.corporateEmail.maxLength")
            .When(command => command.CorporateEmail is not null);
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.Curp)
            .NotEmpty().WithMessage("validation.employee.curp.required")
            .Must(value => Curp.TryCreate(value, out _))
            .WithMessage("validation.employee.curp.invalidStructure");

        RuleFor(command => command.Rfc)
            .NotEmpty().WithMessage("validation.employee.rfc.required")
            .Must(value => Rfc.TryCreate(value, out var rfc) && !rfc.IsLegalEntity)
            .WithMessage("validation.employee.rfc.invalidStructure");

        RuleFor(command => command.SocialSecurityNumber)
            .NotEmpty().WithMessage("validation.employee.socialSecurityNumber.required")
            .Must(value => SocialSecurityNumber.TryCreate(value, out _))
            .WithMessage("validation.employee.socialSecurityNumber.invalidStructure");

        RuleFor(command => command.BirthDate)
            .LessThan(_ => clock.Today)
            .WithMessage("validation.employee.birthDate.mustBePast");

        RuleFor(command => command.HireDate)
            .Must((command, hireDate) => hireDate >= command.BirthDate.AddYears(15))
            .WithMessage("validation.employee.hireDate.belowMinimumWorkingAge");

        RuleFor(command => command.JobPositionLevelId)
            .NotEmpty().WithMessage("validation.employee.jobPositionLevelId.required")
            .MustAsync((id, cancellationToken) => jobPositionLevels.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.employee.jobPositionLevelId.notFound");

        RuleFor(command => command.ProductionLineId)
            .NotEmpty().WithMessage("validation.employee.productionLineId.required")
            .MustAsync((id, cancellationToken) => productionLines.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.employee.productionLineId.notFound");

        RuleFor(command => command.ShiftId)
            .NotEmpty().WithMessage("validation.employee.shiftId.required")
            .MustAsync((id, cancellationToken) => shifts.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.employee.shiftId.notFound");
    }
}
