using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Reads one mixed commission member by identifier.</summary>
/// <param name="Id">Identifier of the membership.</param>
public sealed record GetMixedCommissionMemberByIdQuery(Guid Id) : IQuery<MixedCommissionMemberResult>, ITenantScopedRequest;
