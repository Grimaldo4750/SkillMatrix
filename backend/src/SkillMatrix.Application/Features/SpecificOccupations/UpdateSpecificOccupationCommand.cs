using Mediator;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>
/// Updates the English label of an official specific occupation. <paramref name="OfficialCode" /> and
/// <paramref name="OfficialName" /> are accepted only so an attempt to write them can be
/// detected and refused with <c>Forbidden</c> — they are otherwise fixed by the labour-authority
/// instrument and never change through this operation.
/// </summary>
/// <param name="Id">Identifier of the specific occupation.</param>
/// <param name="EnglishLabel">English label used for internal display only.</param>
/// <param name="OfficialCode">Present only to detect and refuse an attempt to change the official code.</param>
/// <param name="OfficialName">Present only to detect and refuse an attempt to change the official wording.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateSpecificOccupationCommand(
    Guid Id,
    string? EnglishLabel,
    string? OfficialCode,
    string? OfficialName,
    byte[] RowVersion) : ICommand<SpecificOccupationResult>;
