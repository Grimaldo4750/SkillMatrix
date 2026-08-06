using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Registers a worker and opens their first assignment.</summary>
/// <param name="EmployeeNumber">Payroll number, unique within the plant of the assignment.</param>
/// <param name="FirstName">Given name.</param>
/// <param name="PaternalSurname">Surname inherited from the father.</param>
/// <param name="MaternalSurname">Surname inherited from the mother, where one is recorded.</param>
/// <param name="Curp">Population registry code, eighteen characters, official structure.</param>
/// <param name="Rfc">Federal taxpayer registry code, thirteen-character natural-person structure.</param>
/// <param name="SocialSecurityNumber">Social security number, eleven digits.</param>
/// <param name="BirthDate">Date of birth.</param>
/// <param name="HireDate">Date the employment relationship starts.</param>
/// <param name="CorporateEmail">Corporate mail address, where one is issued.</param>
/// <param name="JobPositionLevelId">Identifier of the job position level of the first assignment.</param>
/// <param name="ProductionLineId">Identifier of the production line of the first assignment.</param>
/// <param name="ShiftId">Identifier of the shift of the first assignment.</param>
public sealed record CreateEmployeeCommand(
    string EmployeeNumber,
    string FirstName,
    string PaternalSurname,
    string? MaternalSurname,
    string Curp,
    string Rfc,
    string SocialSecurityNumber,
    DateOnly BirthDate,
    DateOnly HireDate,
    string? CorporateEmail,
    Guid JobPositionLevelId,
    Guid ProductionLineId,
    Guid ShiftId) : ICommand<EmployeeResult>, ITenantScopedRequest;
