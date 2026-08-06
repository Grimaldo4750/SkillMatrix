using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts.Identity;
using SkillMatrix.Application.Features.Identity;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// Exposes the authenticated caller in the field set version 1 published. It is served
/// alongside version 2 rather than replaced, so a consumer written against version 1 is not
/// broken by the move to the identity provider.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/me")]
public sealed class MeController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches the query to its handler.</param>
    public MeController(ISender sender) => this.sender = sender;

    /// <summary>Returns the caller's identifier, profile, and granted capabilities.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The caller, wrapped in the response envelope.</returns>
    [HttpGet]
    [Authorize(Policy = Capabilities.SelfRead)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCurrentUserQuery(), cancellationToken);

        return SuccessResponse(CurrentUserV1Response.From(result));
    }
}
