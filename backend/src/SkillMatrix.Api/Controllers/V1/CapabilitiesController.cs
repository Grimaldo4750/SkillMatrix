using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Application.Features.Capabilities;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// Publishes the capabilities this application enforces, for the identity provider's catalog
/// synchronization to import.
///
/// This is the one endpoint that answers outside the response envelope. The envelope exists for
/// this system's own clients; the consumer here is the identity provider, which reads a plain
/// list. It is also the one endpoint reachable without a token, because the caller is a machine
/// with no user and no organization, and the list discloses only the names of permissions an
/// administrator would see in the provider's own interface anyway.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/capabilities")]
public sealed class CapabilitiesController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches the query to its handler.</param>
    public CapabilitiesController(ISender sender) => this.sender = sender;

    /// <summary>Returns every capability this application enforces, in a fixed order.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The published capabilities, as a plain list.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCapabilityCatalogQuery(), cancellationToken);

        return Ok(result);
    }
}
