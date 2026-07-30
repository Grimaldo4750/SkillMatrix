using System.Reflection;
using Mapster;

namespace SkillMatrix.Application.Common.Mapping;

/// <summary>
/// Discovers and applies the mapping rules declared across the application layer, so that
/// projection rules live beside the slice that needs them rather than in one growing file.
/// </summary>
public static class MappingConfiguration
{
    /// <summary>Scans this assembly for mapping rules and registers them globally.</summary>
    /// <returns>The configuration the registered rules were applied to.</returns>
    public static TypeAdapterConfig Build()
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly());
        return config;
    }
}
