using System;
using System.Collections.Generic;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// A caller the suite can present, described exactly as the identity provider would describe
/// one. The capabilities are held as a list here and emitted as a single space-delimited claim
/// by the test authentication handler, because that is the shape a real token carries — a
/// handler that only works against one claim per capability would pass a suite that emitted
/// them separately and fail against the provider.
/// </summary>
/// <param name="Token">Opaque value the suite presents as a bearer token.</param>
/// <param name="UserId">Identifier of the caller.</param>
/// <param name="DisplayName">Name the provider reports.</param>
/// <param name="Email">Mail address the provider reports.</param>
/// <param name="TenantId">Organization the caller belongs to, absent for a global administrator.</param>
/// <param name="IsGlobalAdministrator">Whether the caller may act across organizations.</param>
/// <param name="Capabilities">Capabilities the token grants.</param>
public sealed record TestPrincipal(
    string Token,
    string UserId,
    string DisplayName,
    string Email,
    Guid? TenantId,
    bool IsGlobalAdministrator,
    IReadOnlyList<string> Capabilities);
