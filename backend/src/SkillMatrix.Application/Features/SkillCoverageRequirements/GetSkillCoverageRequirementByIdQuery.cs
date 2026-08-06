using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Reads one coverage requirement by identifier.</summary>
/// <param name="Id">Identifier of the requirement.</param>
public sealed record GetSkillCoverageRequirementByIdQuery(Guid Id) : IQuery<SkillCoverageRequirementResult>, ITenantScopedRequest;
