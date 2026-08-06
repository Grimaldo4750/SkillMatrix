using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts.People;
using SkillMatrix.Application.Features.EmployeeIdentities;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// The association between a worker and their account at the identity provider. Administering it
/// is a people-administration operation, so it is authorized under the same capability as
/// registering and updating a worker.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/employees/{employeeId:guid}/identity")]
public sealed class EmployeeIdentitiesController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands to their handlers.</param>
    public EmployeeIdentitiesController(ISender sender) => this.sender = sender;

    /// <summary>Associates a worker with an account at the identity provider.</summary>
    /// <param name="employeeId">Identifier of the worker.</param>
    /// <param name="request">The account to associate.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The association, wrapped in the response envelope.</returns>
    [HttpPut]
    [Authorize(Policy = Capabilities.PeopleWrite)]
    public async Task<IActionResult> LinkAsync(
        Guid employeeId,
        [FromBody] LinkEmployeeIdentityRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new LinkEmployeeIdentityCommand(employeeId, request.UserId);
        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Removes the association, leaving the worker's record untouched.</summary>
    /// <param name="employeeId">Identifier of the worker.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>An empty success, wrapped in the response envelope.</returns>
    [HttpDelete]
    [Authorize(Policy = Capabilities.PeopleWrite)]
    public async Task<IActionResult> UnlinkAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        await sender.Send(new UnlinkEmployeeIdentityCommand(employeeId), cancellationToken);

        return NoContentResponse();
    }
}
