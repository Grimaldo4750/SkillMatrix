using Microsoft.AspNetCore.Authorization;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Requires the caller's token to grant at least one of the named capabilities. More than one
/// is accepted so that an endpoint reachable under either a broad or a narrow capability — such
/// as reading an employee record under either people or self access — can be expressed without
/// a bespoke policy.
/// </summary>
public sealed class CapabilityRequirement : IAuthorizationRequirement
{
    /// <summary>Creates the requirement over the capabilities that satisfy it.</summary>
    /// <param name="acceptedCapabilities">Any one of these satisfies the requirement.</param>
    public CapabilityRequirement(params string[] acceptedCapabilities) =>
        AcceptedCapabilities = acceptedCapabilities;

    /// <summary>Capabilities that satisfy the requirement; holding any one is enough.</summary>
    public IReadOnlyList<string> AcceptedCapabilities { get; }
}
