using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.CourseSkills;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Skills a course grants, nested under the course that grants them.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/courses/{courseId:guid}/skills")]
public sealed class CourseSkillsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public CourseSkillsController(ISender sender) => this.sender = sender;

    /// <summary>Lists the skills a course grants.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> ListAsync(
        Guid courseId,
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCourseSkillsQuery(courseId, pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one course-skill link.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid courseId, Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCourseSkillByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Links a skill to the course.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        Guid courseId,
        [FromBody] CreateCourseSkillRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCourseSkillCommand(courseId, request.SkillId, request.GrantedProficiency);
        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a course-skill link.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid courseId,
        Guid id,
        [FromBody] UpdateCourseSkillRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCourseSkillCommand(id, courseId, request.SkillId, request.GrantedProficiency, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a course-skill link. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid courseId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateCourseSkillCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated course-skill link.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid courseId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateCourseSkillCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a course-skill link. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid courseId, Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteCourseSkillCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
