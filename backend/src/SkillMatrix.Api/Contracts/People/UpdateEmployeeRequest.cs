namespace SkillMatrix.Api.Contracts.People;

/// <summary>Body of a request to replace the writable fields of an employee.</summary>
public sealed class UpdateEmployeeRequest
{
    /// <summary>Payroll number, unique within the plant of the current assignment.</summary>
    public required string EmployeeNumber { get; init; }

    /// <summary>Given name.</summary>
    public required string FirstName { get; init; }

    /// <summary>Surname inherited from the father.</summary>
    public required string PaternalSurname { get; init; }

    /// <summary>Surname inherited from the mother, where one is recorded.</summary>
    public string? MaternalSurname { get; init; }

    /// <summary>Population registry code, eighteen characters, official structure.</summary>
    public required string Curp { get; init; }

    /// <summary>Federal taxpayer registry code, thirteen-character natural-person structure.</summary>
    public required string Rfc { get; init; }

    /// <summary>Social security number, eleven digits.</summary>
    public required string SocialSecurityNumber { get; init; }

    /// <summary>Date of birth.</summary>
    public required DateOnly BirthDate { get; init; }

    /// <summary>Date the employment relationship started.</summary>
    public required DateOnly HireDate { get; init; }

    /// <summary>Corporate mail address, where one is issued.</summary>
    public string? CorporateEmail { get; init; }

    /// <summary>Identifier of the job position level currently held.</summary>
    public required Guid JobPositionLevelId { get; init; }

    /// <summary>Identifier of the production line currently worked.</summary>
    public required Guid ProductionLineId { get; init; }

    /// <summary>Identifier of the shift currently worked.</summary>
    public required Guid ShiftId { get; init; }

    /// <summary>Why the assignment changed, carried only when it does.</summary>
    public string? AssignmentChangeReason { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
