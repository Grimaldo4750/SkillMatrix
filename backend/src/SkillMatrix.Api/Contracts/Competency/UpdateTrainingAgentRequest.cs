namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to replace the writable fields of a training agent.</summary>
public sealed class UpdateTrainingAgentRequest
{
    /// <summary>Whether the agent is internal to the company or contracted.</summary>
    public required string Kind { get; init; }

    /// <summary>Identifier of the delivering employee. Required only when internal.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Registered name of the provider. Required only when external.</summary>
    public string? LegalName { get; init; }

    /// <summary>Taxpayer registry code of the provider. Required only when external.</summary>
    public string? Rfc { get; init; }

    /// <summary>Labour-authority registration number. Required only when external.</summary>
    public string? StpsRegistrationNumber { get; init; }

    /// <summary>Last day the registration is current. Required only when external.</summary>
    public DateOnly? RegistrationValidUntil { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
