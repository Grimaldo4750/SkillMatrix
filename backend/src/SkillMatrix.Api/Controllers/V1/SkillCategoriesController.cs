using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.SkillCategories;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Groupings of related skills.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/skill-categories")]
public sealed class SkillCategoriesController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public SkillCategoriesController(ISender sender) => this.sender = sender;

    /// <summary>Lists skill categories.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetSkillCategoriesQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one skill category.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSkillCategoryByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a skill category.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateSkillCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateSkillCategoryCommand(request.Code, request.Name, request.Description);
        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a skill category.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateSkillCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSkillCategoryCommand(id, request.Code, request.Name, request.Description, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a skill category. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateSkillCategoryCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated skill category.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateSkillCategoryCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a skill category that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteSkillCategoryCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
