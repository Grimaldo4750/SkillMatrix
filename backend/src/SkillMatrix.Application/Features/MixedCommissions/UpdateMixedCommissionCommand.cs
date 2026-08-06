using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Replaces the writable fields of a mixed commission.</summary>
/// <param name="Id">Identifier of the commission.</param>
/// <param name="PlantId">Identifier of the work centre the commission serves.</param>
/// <param name="EstablishedOn">Date the commission was constituted.</param>
/// <param name="RegistrationIdentifier">Registration reference given by the labour authority, where one was issued.</param>
/// <param name="ValidFrom">First day of the validity period.</param>
/// <param name="ValidTo">Last day of the validity period.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateMixedCommissionCommand(
    Guid Id,
    Guid PlantId,
    DateOnly EstablishedOn,
    string? RegistrationIdentifier,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    byte[] RowVersion) : ICommand<MixedCommissionResult>, ITenantScopedRequest;
