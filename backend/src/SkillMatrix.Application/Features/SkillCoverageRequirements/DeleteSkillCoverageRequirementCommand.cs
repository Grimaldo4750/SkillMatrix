using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Removes a coverage requirement.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteSkillCoverageRequirementCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
