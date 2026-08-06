using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Api.Common;

/// <summary>
/// Reads the row version a hard-delete request must supply through the <c>If-Match</c> header,
/// since <c>DELETE</c> carries no body. The value is the same base64 representation the JSON
/// envelope uses for a <c>rowVersion</c> field elsewhere.
/// </summary>
public static class IfMatchRowVersion
{
    /// <summary>Reads and decodes the <c>If-Match</c> header, refusing the request when it is absent or malformed.</summary>
    /// <param name="request">The incoming hard-delete request.</param>
    /// <returns>The row version the caller last read.</returns>
    /// <exception cref="ValidationFailedException">The header is missing or not valid base64.</exception>
    public static byte[] Require(HttpRequest request)
    {
        if (!request.Headers.TryGetValue("If-Match", out var values) || values.Count == 0 || values[0] is not { } raw)
        {
            throw new ValidationFailedException([new FieldError("ifMatch", "validation.catalog.ifMatch.required")]);
        }

        try
        {
            return Convert.FromBase64String(raw.Trim('"'));
        }
        catch (FormatException)
        {
            throw new ValidationFailedException([new FieldError("ifMatch", "validation.catalog.ifMatch.malformed")]);
        }
    }
}
