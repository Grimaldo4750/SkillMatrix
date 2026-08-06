using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts.Risk;
using SkillMatrix.Application.Features.RiskThresholds;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// The score bands of the risk matrix. Only ever valid as a whole, so it exposes list, read,
/// and an atomic whole-set replacement — no per-record create, update, or delete.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/risk-thresholds")]
public sealed class RiskThresholdsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public RiskThresholdsController(ISender sender) => this.sender = sender;

    /// <summary>Lists the score bands of the risk matrix.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.RiskRead)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRiskThresholdsQuery(), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one score band.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.RiskRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRiskThresholdByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Replaces the whole set of risk thresholds atomically. Rejected unless the submitted bands
    /// cover every score from 1 to 25 with no gap and no overlap.
    /// </summary>
    [HttpPut]
    [Authorize(Policy = Capabilities.RiskWrite)]
    public async Task<IActionResult> ReplaceAsync(
        [FromBody] ReplaceRiskThresholdsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ReplaceRiskThresholdsCommand(
            request.Thresholds
                .Select(item => new RiskThresholdInput(item.MinimumScore, item.MaximumScore, item.RiskLevelName, item.ColorToken))
                .ToList());

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
