using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SkillMatrix.Api.Common;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Exceptions;

namespace SkillMatrix.Api.Middleware;

/// <summary>
/// Translates every exception that escapes a request into the response envelope, in the one
/// place this translation happens. No response body produced here ever contains exception text,
/// a stack trace, or a database or provider message — only a response code and a translation
/// key, with field-level errors or blocking references where the failure carries them.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly RequestDelegate next;
    private readonly ILogger<ExceptionHandlingMiddleware> logger;

    /// <summary>Creates the middleware over the rest of the pipeline and a logger.</summary>
    /// <param name="next">The rest of the request pipeline.</param>
    /// <param name="logger">Destination for the structured failure record.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    /// <summary>Runs the rest of the pipeline and translates any exception it raises.</summary>
    /// <param name="context">The request being handled.</param>
    /// <returns>A task that completes when the request has been handled.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await WriteEnvelopeAsync(context, exception);
        }
    }

    private async Task WriteEnvelopeAsync(HttpContext context, Exception exception)
    {
        var resolution = Resolve(exception);

        if (resolution.ResponseCode == ResponseCode.UnexpectedError)
        {
            logger.LogError(exception, "Unhandled exception on {Path}", context.Request.Path);
        }
        else
        {
            logger.LogWarning(
                exception,
                "Request to {Path} refused with {ResponseCode}",
                context.Request.Path,
                resolution.ResponseCode);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = ResponseCodeHttpMapper.ToHttpStatusCode(resolution.ResponseCode);

        var envelope = new Envelope<object?>(
            resolution.ResponseCode,
            resolution.Message,
            resolution.Data,
            resolution.Errors);

        await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, SerializerOptions));
    }

    private static ExceptionResolution Resolve(Exception exception) => exception switch
    {
        ValidationFailedException validation =>
            new ExceptionResolution(ResponseCode.ValidationFailed, "response.validationFailed", validation.Errors, null),

        NotFoundException notFound =>
            new ExceptionResolution(ResponseCode.NotFound, notFound.Message, null, null),

        ConflictException conflict =>
            new ExceptionResolution(ResponseCode.Conflict, conflict.TranslationKey, null, null),

        BusinessRuleViolationException businessRule =>
            new ExceptionResolution(
                ResponseCode.BusinessRuleViolation,
                businessRule.TranslationKey,
                null,
                businessRule.BlockingReferences is { Count: > 0 } references
                    ? new { blockingReferences = references }
                    : null),

        ForbiddenException forbidden =>
            new ExceptionResolution(ResponseCode.Forbidden, forbidden.TranslationKey, null, null),

        RegulatedRecordDeletionException regulated =>
            new ExceptionResolution(ResponseCode.BusinessRuleViolation, regulated.Message, null, null),

        ImmutableFieldException immutable =>
            new ExceptionResolution(ResponseCode.Forbidden, immutable.Message, null, null),

        DomainRuleViolationException domainRule =>
            new ExceptionResolution(ResponseCode.ValidationFailed, domainRule.TranslationKey, null, null),

        DbUpdateConcurrencyException =>
            new ExceptionResolution(ResponseCode.Conflict, "error.catalog.rowVersionMismatch", null, null),

        _ => new ExceptionResolution(ResponseCode.UnexpectedError, "error.unexpected", null, null),
    };

    private sealed record ExceptionResolution(
        ResponseCode ResponseCode,
        string Message,
        IReadOnlyList<FieldError>? Errors,
        object? Data);
}
