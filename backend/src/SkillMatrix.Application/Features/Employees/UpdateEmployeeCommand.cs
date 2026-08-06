using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Replaces the writable fields of an employee. When the job position level, production line,
/// or shift differs from the currently open assignment, the current assignment is closed and a
/// new one is opened — it is never edited in place.
/// </summary>
/// <param name="Id">Identifier of the employee.</param>
/// <param name="EmployeeNumber">Payroll number, unique within the plant of the assignment.</param>
/// <param name="FirstName">Given name.</param>
/// <param name="PaternalSurname">Surname inherited from the father.</param>
/// <param name="MaternalSurname">Surname inherited from the mother, where one is recorded.</param>
/// <param name="Curp">Population registry code, eighteen characters, official structure.</param>
/// <param name="Rfc">Federal taxpayer registry code, thirteen-character natural-person structure.</param>
/// <param name="SocialSecurityNumber">Social security number, eleven digits.</param>
/// <param name="BirthDate">Date of birth.</param>
/// <param name="HireDate">Date the employment relationship started.</param>
/// <param name="CorporateEmail">Corporate mail address, where one is issued.</param>
/// <param name="JobPositionLevelId">Identifier of the job position level currently held.</param>
/// <param name="ProductionLineId">Identifier of the production line currently worked.</param>
/// <param name="ShiftId">Identifier of the shift currently worked.</param>
/// <param name="AssignmentChangeReason">Why the assignment changed, recorded only when it does.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateEmployeeCommand(
    Guid Id,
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
    Guid ShiftId,
    string? AssignmentChangeReason,
    byte[] RowVersion) : ICommand<EmployeeResult>, ITenantScopedRequest;
