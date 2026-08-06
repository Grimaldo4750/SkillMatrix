using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Common;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// Base for every versioned controller. It builds the response envelope for the successful
/// shapes an action can produce and maps it to the correct HTTP status; every failure path is
/// handled once, centrally, by the exception-to-envelope middleware, so no controller action
/// constructs an error envelope itself.
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Wraps a successful read or update as a 200 response.</summary>
    /// <typeparam name="T">The kind of payload being returned.</typeparam>
    /// <param name="data">The payload.</param>
    /// <returns>The mapped action result.</returns>
    protected ObjectResult SuccessResponse<T>(T data) =>
        ToActionResult(Envelope<T>.Success(data));

    /// <summary>Wraps a newly created record as a 201 response.</summary>
    /// <typeparam name="T">The kind of payload being returned.</typeparam>
    /// <param name="data">The created record.</param>
    /// <returns>The mapped action result.</returns>
    protected ObjectResult CreatedResponse<T>(T data) =>
        ToActionResult(Envelope<T>.Created(data));

    /// <summary>Reports a successful operation that carries no payload, as a 204 response.</summary>
    /// <returns>The mapped action result.</returns>
    protected ObjectResult NoContentResponse() =>
        ToActionResult(Envelope<object?>.NoContent());

    private ObjectResult ToActionResult<T>(Envelope<T> envelope) =>
        StatusCode(ResponseCodeHttpMapper.ToHttpStatusCode(envelope.ResponseCode), envelope);
}
