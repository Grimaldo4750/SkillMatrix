using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>
/// Registers whoever delivers training. An internal agent requires <paramref name="EmployeeId" />
/// and forbids the four external fields; an external agent requires all four and forbids
/// <paramref name="EmployeeId" />.
/// </summary>
/// <param name="Kind">Whether the agent is internal to the company or contracted.</param>
/// <param name="EmployeeId">Identifier of the delivering employee. Required only when internal.</param>
/// <param name="LegalName">Registered name of the provider. Required only when external.</param>
/// <param name="Rfc">Taxpayer registry code of the provider. Required only when external.</param>
/// <param name="StpsRegistrationNumber">Labour-authority registration number. Required only when external.</param>
/// <param name="RegistrationValidUntil">Last day the registration is current. Required only when external.</param>
public sealed record CreateTrainingAgentCommand(
    string Kind,
    Guid? EmployeeId,
    string? LegalName,
    string? Rfc,
    string? StpsRegistrationNumber,
    DateOnly? RegistrationValidUntil) : ICommand<TrainingAgentResult>, ITenantScopedRequest;
