namespace SkillMatrix.Application.Features.Employees;

/// <summary>A worker, as returned to a caller.</summary>
/// <param name="Id">Identifier of the employee.</param>
/// <param name="EmployeeNumber">Payroll number, unique within the plant of the current assignment.</param>
/// <param name="FirstName">Given name.</param>
/// <param name="PaternalSurname">Surname inherited from the father.</param>
/// <param name="MaternalSurname">Surname inherited from the mother, where recorded.</param>
/// <param name="Curp">Population registry code.</param>
/// <param name="Rfc">Federal taxpayer registry code.</param>
/// <param name="SocialSecurityNumber">Social security number.</param>
/// <param name="BirthDate">Date of birth.</param>
/// <param name="HireDate">Date the employment relationship started.</param>
/// <param name="TerminationDate">Date the employment relationship ended, where it has.</param>
/// <param name="CorporateEmail">Corporate mail address, where one is issued.</param>
/// <param name="IsActive">Whether the employee is currently active.</param>
/// <param name="CreatedOn">Instant the employee was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record EmployeeResult(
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
    DateOnly? TerminationDate,
    string? CorporateEmail,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
