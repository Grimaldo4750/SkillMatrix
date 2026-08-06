using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Application.Features.Identity;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Exposes the authenticated caller as resolved by the simulated identity scaffold.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/me")]
public sealed class MeController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches the query to its handler.</param>
    public MeController(ISender sender) => this.sender = sender;

    /// <summary>Returns the caller's identifier, mocked profile, and granted scopes.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The caller, wrapped in the response envelope.</returns>
    [HttpGet]
    [Authorize(Policy = Scopes.SelfRead)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCurrentUserQuery(), cancellationToken);

        return SuccessResponse(result);
    }
}
