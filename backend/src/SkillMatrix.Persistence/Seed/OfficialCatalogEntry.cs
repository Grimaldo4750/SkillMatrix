namespace SkillMatrix.Persistence.Seed;

/// <summary>One row of an official STPS catalog, as read from its JSON seed source.</summary>
/// <param name="OfficialCode">Code published by the labour authority. Immutable once seeded.</param>
/// <param name="OfficialName">Spanish wording published by the labour authority. Immutable once seeded.</param>
/// <param name="EnglishLabel">Optional English label, editable afterwards through the API.</param>
public sealed record OfficialCatalogEntry(string OfficialCode, string OfficialName, string? EnglishLabel);
