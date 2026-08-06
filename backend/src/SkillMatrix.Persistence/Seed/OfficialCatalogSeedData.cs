using System.Text.Json;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Seed;

/// <summary>
/// Reads the official STPS thematic-area and specific-occupation catalogs from the JSON files
/// in <c>Seed/OfficialCatalogs/</c> and turns them into entities. The files ship empty; see
/// <c>Seed/OfficialCatalogs/README.md</c> for why and for the maintainer's responsibility to
/// populate them.
/// </summary>
public static class OfficialCatalogSeedData
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>Loads the seeded thematic areas from their JSON source.</summary>
    /// <param name="contentRootPath">Root path the application was started from.</param>
    /// <returns>The thematic areas found in the source file, possibly empty.</returns>
    public static IReadOnlyList<ThematicArea> BuildThematicAreas(string contentRootPath)
    {
        var entries = ReadEntries(contentRootPath, "thematic-areas.json");

        return entries
            .Select(entry => new ThematicArea
            {
                OfficialCode = entry.OfficialCode,
                OfficialName = entry.OfficialName,
                EnglishLabel = entry.EnglishLabel,
            })
            .ToList();
    }

    /// <summary>Loads the seeded specific occupations from their JSON source.</summary>
    /// <param name="contentRootPath">Root path the application was started from.</param>
    /// <returns>The specific occupations found in the source file, possibly empty.</returns>
    public static IReadOnlyList<SpecificOccupation> BuildSpecificOccupations(string contentRootPath)
    {
        var entries = ReadEntries(contentRootPath, "specific-occupations.json");

        return entries
            .Select(entry => new SpecificOccupation
            {
                OfficialCode = entry.OfficialCode,
                OfficialName = entry.OfficialName,
                EnglishLabel = entry.EnglishLabel,
            })
            .ToList();
    }

    private static IReadOnlyList<OfficialCatalogEntry> ReadEntries(string contentRootPath, string fileName)
    {
        var path = Path.Combine(contentRootPath, "Seed", "OfficialCatalogs", fileName);

        if (!File.Exists(path))
        {
            return [];
        }

        using var stream = File.OpenRead(path);
        var entries = JsonSerializer.Deserialize<List<OfficialCatalogEntry>>(stream, SerializerOptions);

        return entries ?? [];
    }
}
