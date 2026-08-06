using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Deactivates a job position. The row is never removed.</summary>
/// <param name="Id">Identifier of the job position.</param>
/// <param name="Reason">Why the job position is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateJobPositionCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<JobPositionResult>, IReasonedCommand, ITenantScopedRequest;
