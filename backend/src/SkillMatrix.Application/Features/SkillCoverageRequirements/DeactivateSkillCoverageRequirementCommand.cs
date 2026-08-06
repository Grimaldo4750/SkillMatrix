using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Deactivates a coverage requirement. The row is never removed.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="Reason">Why the requirement is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateSkillCoverageRequirementCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SkillCoverageRequirementResult>, IReasonedCommand, ITenantScopedRequest;
