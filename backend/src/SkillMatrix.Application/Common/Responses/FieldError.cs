namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// One field-level failure. The message is a translation key so that all user-facing wording is
/// owned by the presentation layer.
/// </summary>
/// <param name="Field">Path of the offending request property, in camel case.</param>
/// <param name="Message">Translation key identifying the rule that was broken.</param>
public sealed record FieldError(string Field, string Message);
