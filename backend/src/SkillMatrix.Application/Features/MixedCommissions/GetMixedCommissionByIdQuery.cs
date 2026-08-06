using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Reads one mixed commission by identifier.</summary>
/// <param name="Id">Identifier of the commission.</param>
public sealed record GetMixedCommissionByIdQuery(Guid Id) : IQuery<MixedCommissionResult>, ITenantScopedRequest;
