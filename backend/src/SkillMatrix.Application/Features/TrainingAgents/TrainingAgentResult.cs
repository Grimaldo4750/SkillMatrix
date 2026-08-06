namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Whoever delivers training, as returned to a caller.</summary>
/// <param name="Id">Identifier of the agent.</param>
/// <param name="Kind">Whether the agent is internal to the company or contracted.</param>
/// <param name="EmployeeId">Identifier of the delivering employee. Present only for an internal agent.</param>
/// <param name="LegalName">Registered name of the provider. Present only for an external agent.</param>
/// <param name="Rfc">Taxpayer registry code of the provider. Present only for an external agent.</param>
/// <param name="StpsRegistrationNumber">Labour-authority registration number. Present only for an external agent.</param>
/// <param name="RegistrationValidUntil">Last day the registration is current. Present only for an external agent.</param>
/// <param name="IsActive">Whether the agent is currently active.</param>
/// <param name="CreatedOn">Instant the agent was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record TrainingAgentResult(
    Guid Id,
    string Kind,
    Guid? EmployeeId,
    string? LegalName,
    string? Rfc,
    string? StpsRegistrationNumber,
    DateOnly? RegistrationValidUntil,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
