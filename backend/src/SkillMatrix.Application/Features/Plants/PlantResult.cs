namespace SkillMatrix.Application.Features.Plants;

/// <summary>A work centre, as returned to a caller.</summary>
/// <param name="Id">Identifier of the plant.</param>
/// <param name="Code">Short code that identifies the plant.</param>
/// <param name="Name">Common name of the plant.</param>
/// <param name="LegalName">Registered company name.</param>
/// <param name="Rfc">Federal taxpayer registry code of the operating legal entity.</param>
/// <param name="Address">Street address of the work centre.</param>
/// <param name="TimeZoneId">Time zone identifier used to render this plant's dates.</param>
/// <param name="IsActive">Whether the plant is currently active.</param>
/// <param name="CreatedOn">Instant the plant was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record PlantResult(
    Guid Id,
    string Code,
    string Name,
    string LegalName,
    string Rfc,
    string Address,
    string TimeZoneId,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
