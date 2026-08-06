using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Application.Features.RiskMatrix;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// The risk matrix as a whole.
///
/// This is the only way rows of the scales come into existence, and it creates all of them at
/// once. There is deliberately no endpoint that adds a single level or band: that absence is
/// what keeps the matrix a fixed five by five, and creating the set whole does not weaken it.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/risk-matrix")]
public sealed class RiskMatrixController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches the command to its handler.</param>
    public RiskMatrixController(ISender sender) => this.sender = sender;

    /// <summary>Creates this organization's risk matrix, refusing when one already exists.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>How many rows of each kind were created, wrapped in the response envelope.</returns>
    [HttpPost]
    [Authorize(Policy = Capabilities.RiskWrite)]
    public async Task<IActionResult> ProvisionAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ProvisionRiskMatrixCommand(), cancellationToken);

        return CreatedResponse(result);
    }
}
