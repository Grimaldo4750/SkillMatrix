namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The uniform wrapper carried by every response, successful or failed. Nothing leaves the
/// application unwrapped, and no human-readable sentence ever appears in it.
/// </summary>
/// <typeparam name="T">The kind of payload the response carries.</typeparam>
/// <param name="ResponseCode">Outcome of the operation.</param>
/// <param name="Message">Translation key describing the outcome.</param>
/// <param name="Data">The payload, where the outcome carries one.</param>
/// <param name="Errors">Field-level failures, where validation refused the request.</param>
public sealed record Envelope<T>(
    ResponseCode ResponseCode,
    string Message,
    T? Data,
    IReadOnlyList<FieldError>? Errors)
{
    /// <summary>Wraps a payload as a successful read or update.</summary>
    /// <param name="data">The payload to carry.</param>
    /// <returns>The wrapped payload.</returns>
    public static Envelope<T> Success(T data) =>
        new(ResponseCode.Success, "response.success", data, null);

    /// <summary>Wraps a payload as a newly created record.</summary>
    /// <param name="data">The created record.</param>
    /// <returns>The wrapped payload.</returns>
    public static Envelope<T> Created(T data) =>
        new(ResponseCode.Created, "response.created", data, null);

    /// <summary>Reports a successful operation that carries no payload.</summary>
    /// <returns>The empty response.</returns>
    public static Envelope<T> NoContent() =>
        new(ResponseCode.NoContent, "response.noContent", default, null);
}
