using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts.Risk;
using SkillMatrix.Application.Features.RiskImpactLevels;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// The five impact levels of the risk matrix. Seeded and fixed in size: only list, read,
/// and update are exposed.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/risk-impact-levels")]
public sealed class RiskImpactLevelsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public RiskImpactLevelsController(ISender sender) => this.sender = sender;

    /// <summary>Lists the five impact levels.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.RiskRead)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRiskImpactLevelsQuery(), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one impact level.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.RiskRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRiskImpactLevelByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Replaces the wording and colour token of a impact level. <c>value</c> is immutable.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.RiskWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateRiskImpactLevelRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateRiskImpactLevelCommand(id, request.Name, request.Description, request.ColorToken, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
