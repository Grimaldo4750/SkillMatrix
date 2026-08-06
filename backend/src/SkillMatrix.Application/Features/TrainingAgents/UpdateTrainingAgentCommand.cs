using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Replaces the writable fields of a training agent.</summary>
/// <param name="Id">Identifier of the agent.</param>
/// <param name="Kind">Whether the agent is internal to the company or contracted.</param>
/// <param name="EmployeeId">Identifier of the delivering employee. Required only when internal.</param>
/// <param name="LegalName">Registered name of the provider. Required only when external.</param>
/// <param name="Rfc">Taxpayer registry code of the provider. Required only when external.</param>
/// <param name="StpsRegistrationNumber">Labour-authority registration number. Required only when external.</param>
/// <param name="RegistrationValidUntil">Last day the registration is current. Required only when external.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateTrainingAgentCommand(
    Guid Id,
    string Kind,
    Guid? EmployeeId,
    string? LegalName,
    string? Rfc,
    string? StpsRegistrationNumber,
    DateOnly? RegistrationValidUntil,
    byte[] RowVersion) : ICommand<TrainingAgentResult>, ITenantScopedRequest;
