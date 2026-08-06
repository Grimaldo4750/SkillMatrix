using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Writes the two identity failures as the same response envelope every other endpoint returns.
/// Both happen before the request reaches the mediator pipeline or the exception-handling
/// middleware, so without this a caller would receive an empty body for a refusal and the
/// envelope for everything else.
///
/// Neither response says anything about why the token was refused. Distinguishing an expired
/// token from one signed by another issuer would tell an unauthenticated caller something about
/// the deployment, and a client cannot act differently on the distinction anyway.
/// </summary>
public sealed class EnvelopeJwtBearerEvents : JwtBearerEvents
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>Creates the events, wiring the challenge and forbidden outcomes to the envelope.</summary>
    public EnvelopeJwtBearerEvents()
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();

            await WriteEnvelopeAsync(
                context.HttpContext,
                StatusCodes.Status401Unauthorized,
                ResponseCode.Unauthenticated,
                "error.identity.unauthenticated");
        };

        OnForbidden = context => WriteEnvelopeAsync(
            context.HttpContext,
            StatusCodes.Status403Forbidden,
            ResponseCode.Forbidden,
            "error.identity.forbidden");
    }

    private static async Task WriteEnvelopeAsync(
        HttpContext context,
        int statusCode,
        ResponseCode responseCode,
        string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var envelope = new Envelope<object?>(responseCode, message, null, null);

        await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, SerializerOptions));
    }
}
