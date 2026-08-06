using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Restores a deactivated coverage requirement to the active state.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="Reason">Why the requirement is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateSkillCoverageRequirementCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SkillCoverageRequirementResult>, IReasonedCommand, ITenantScopedRequest;
