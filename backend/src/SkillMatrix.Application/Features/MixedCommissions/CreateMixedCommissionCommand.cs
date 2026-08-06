using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Constitutes a mixed commission for a plant.</summary>
/// <param name="PlantId">Identifier of the work centre the commission serves.</param>
/// <param name="EstablishedOn">Date the commission was constituted.</param>
/// <param name="RegistrationIdentifier">Registration reference given by the labour authority, where one was issued.</param>
/// <param name="ValidFrom">First day of the validity period.</param>
/// <param name="ValidTo">Last day of the validity period.</param>
public sealed record CreateMixedCommissionCommand(
    Guid PlantId,
    DateOnly EstablishedOn,
    string? RegistrationIdentifier,
    DateOnly ValidFrom,
    DateOnly ValidTo) : ICommand<MixedCommissionResult>, ITenantScopedRequest;
