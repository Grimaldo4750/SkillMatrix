using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Restores a deactivated job position level to the active state.</summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="Reason">Why the level is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateJobPositionLevelCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<JobPositionLevelResult>, IReasonedCommand, ITenantScopedRequest;
