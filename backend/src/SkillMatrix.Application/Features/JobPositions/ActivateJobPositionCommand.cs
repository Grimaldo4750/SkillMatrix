using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Restores a deactivated job position to the active state.</summary>
/// <param name="Id">Identifier of the job position.</param>
/// <param name="Reason">Why the job position is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateJobPositionCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<JobPositionResult>, IReasonedCommand, ITenantScopedRequest;
