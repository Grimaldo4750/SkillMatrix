using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Restores a deactivated job position requirement to the active state.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="Reason">Why the requirement is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateJobPositionRequirementCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<JobPositionRequirementResult>, IReasonedCommand, ITenantScopedRequest;
