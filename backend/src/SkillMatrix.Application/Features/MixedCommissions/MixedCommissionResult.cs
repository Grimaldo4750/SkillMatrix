namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>The mixed training, instruction and productivity commission of a plant, as returned to a caller.</summary>
/// <param name="Id">Identifier of the commission.</param>
/// <param name="PlantId">Identifier of the work centre the commission serves.</param>
/// <param name="EstablishedOn">Date the commission was constituted.</param>
/// <param name="RegistrationIdentifier">Registration reference given by the labour authority, where one was issued.</param>
/// <param name="ValidFrom">First day of the validity period.</param>
/// <param name="ValidTo">Last day of the validity period.</param>
/// <param name="Status">Lifecycle state of the commission.</param>
/// <param name="IsLegallyRequired">Whether headcount obliged the work centre to constitute the commission.</param>
/// <param name="IsActive">Whether the commission is currently active.</param>
/// <param name="CreatedOn">Instant the commission was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record MixedCommissionResult(
    Guid Id,
    Guid PlantId,
    DateOnly EstablishedOn,
    string? RegistrationIdentifier,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    string Status,
    bool IsLegallyRequired,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
