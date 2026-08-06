using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Api.Common;

/// <summary>
/// The one place the constitutional mapping from <see cref="ResponseCode" /> to HTTP status is
/// expressed. The numeric response codes are a published contract; this mapping is what keeps
/// the HTTP surface consistent with it.
/// </summary>
public static class ResponseCodeHttpMapper
{
    /// <summary>Resolves the HTTP status code for a response code.</summary>
    /// <param name="responseCode">The outcome being mapped.</param>
    /// <returns>The HTTP status code the constitution assigns to it.</returns>
    public static int ToHttpStatusCode(ResponseCode responseCode) => responseCode switch
    {
        ResponseCode.Success => StatusCodes.Status200OK,
        ResponseCode.Created => StatusCodes.Status201Created,
        ResponseCode.Accepted => StatusCodes.Status202Accepted,
        ResponseCode.NoContent => StatusCodes.Status204NoContent,
        ResponseCode.ValidationFailed => StatusCodes.Status400BadRequest,
        ResponseCode.Unauthenticated => StatusCodes.Status401Unauthorized,
        ResponseCode.Forbidden => StatusCodes.Status403Forbidden,
        ResponseCode.NotFound => StatusCodes.Status404NotFound,
        ResponseCode.Conflict => StatusCodes.Status409Conflict,
        ResponseCode.BusinessRuleViolation => StatusCodes.Status422UnprocessableEntity,
        ResponseCode.RateLimited => StatusCodes.Status429TooManyRequests,
        ResponseCode.UnexpectedError => StatusCodes.Status500InternalServerError,
        ResponseCode.DependencyUnavailable => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status500InternalServerError,
    };
}
