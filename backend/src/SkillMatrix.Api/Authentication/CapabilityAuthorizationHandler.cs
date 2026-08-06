using Microsoft.AspNetCore.Authorization;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Succeeds when the caller's token grants any capability the requirement accepts, or when the
/// caller is a global administrator.
///
/// The global-administrator bypass is not a convenience: such a caller carries no capability
/// claims at all, so without it every endpoint would refuse them. A capability the application
/// does not recognize matches no requirement, so an unfamiliar value can never widen access.
/// </summary>
public sealed class CapabilityAuthorizationHandler : AuthorizationHandler<CapabilityRequirement>
{
    /// <inheritdoc />
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CapabilityRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(requirement);

        if (PermissionClaim.IsGlobalAdministrator(context.User))
        {
            context.Succeed(requirement);

            return Task.CompletedTask;
        }

        var granted = PermissionClaim.Read(context.User);

        if (requirement.AcceptedCapabilities.Any(capability => granted.Contains(capability)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
