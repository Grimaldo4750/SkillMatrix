using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Domain.Entities.People;

/// <summary>
/// A worker. The subject of every training record, certification, and legal report, which is
/// why this is a regulated record that is never removed from the table.
/// </summary>
public sealed class Employee : TenantEntity
{
    /// <summary>Payroll number, unique within the plant the employee is currently assigned to.</summary>
    public required string EmployeeNumber { get; set; }

    /// <summary>Given name.</summary>
    public required string FirstName { get; set; }

    /// <summary>Surname inherited from the father, as it appears on official records.</summary>
    public required string PaternalSurname { get; set; }

    /// <summary>Surname inherited from the mother, where one is recorded.</summary>
    public string? MaternalSurname { get; set; }

    /// <summary>Personal population registry code, unique across the whole system.</summary>
    public required Curp Curp { get; set; }

    /// <summary>Federal taxpayer registry code in its natural-person shape.</summary>
    public required Rfc Rfc { get; set; }

    /// <summary>Social security number assigned by the national institute.</summary>
    public required SocialSecurityNumber SocialSecurityNumber { get; set; }

    /// <summary>Date of birth.</summary>
    public required DateOnly BirthDate { get; set; }

    /// <summary>Date the employment relationship started.</summary>
    public required DateOnly HireDate { get; set; }

    /// <summary>Date the employment relationship ended, where it has.</summary>
    public DateOnly? TerminationDate { get; set; }

    /// <summary>Corporate mail address, where one is issued.</summary>
    public string? CorporateEmail { get; set; }

    /// <summary>Dated assignments to a job position level, production line, and shift.</summary>
    public ICollection<EmployeeAssignment> Assignments { get; } = [];

    /// <summary>Full legal name as it appears on a labour skill certificate.</summary>
    /// <returns>The given name followed by both surnames.</returns>
    public string FullName() =>
        string.Join(' ', new[] { FirstName, PaternalSurname, MaternalSurname }
            .Where(part => !string.IsNullOrWhiteSpace(part)));
}
