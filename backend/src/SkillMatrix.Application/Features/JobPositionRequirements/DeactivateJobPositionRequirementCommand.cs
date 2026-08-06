using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Deactivates a job position requirement. The row is never removed.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="Reason">Why the requirement is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateJobPositionRequirementCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<JobPositionRequirementResult>, IReasonedCommand, ITenantScopedRequest;
