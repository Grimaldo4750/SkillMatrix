using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Publishes the capability vocabulary the authorization policies are registered from, so the
/// catalog the identity provider imports and the checks the endpoints perform are the same list.
/// </summary>
public sealed class CapabilityCatalog : ICapabilityCatalog
{
    private static readonly IReadOnlyList<CapabilityDescriptor> Descriptors = Capabilities.All
        .Select(capability => new CapabilityDescriptor(capability.Name, capability.Description, capability.Group))
        .ToArray();

    /// <inheritdoc />
    public IReadOnlyList<CapabilityDescriptor> GetAll() => Descriptors;
}
