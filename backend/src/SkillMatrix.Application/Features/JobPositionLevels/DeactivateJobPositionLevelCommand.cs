using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Deactivates a job position level. The row is never removed.</summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="Reason">Why the level is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateJobPositionLevelCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<JobPositionLevelResult>, IReasonedCommand, ITenantScopedRequest;
