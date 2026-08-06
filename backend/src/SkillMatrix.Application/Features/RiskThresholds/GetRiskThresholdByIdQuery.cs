using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>Reads one score band by identifier.</summary>
/// <param name="Id">Identifier of the band.</param>
public sealed record GetRiskThresholdByIdQuery(Guid Id) : IQuery<RiskThresholdResult>, ITenantScopedRequest;
