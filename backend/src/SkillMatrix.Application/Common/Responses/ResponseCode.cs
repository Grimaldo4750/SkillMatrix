namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The outcome of an operation, carried by every response. The numeric values are a published
/// contract: a value is never renumbered or repurposed, and a new outcome is appended with a
/// new value.
/// </summary>
public enum ResponseCode
{
    /// <summary>The operation succeeded and a payload accompanies it.</summary>
    Success = 0,

    /// <summary>A record was created and accompanies the response.</summary>
    Created = 1,

    /// <summary>The operation was accepted for later processing.</summary>
    Accepted = 2,

    /// <summary>The operation succeeded and no payload accompanies it.</summary>
    NoContent = 3,

    /// <summary>One or more supplied fields failed validation.</summary>
    ValidationFailed = 100,

    /// <summary>No caller identity was presented, or the one presented was not recognized.</summary>
    Unauthenticated = 101,

    /// <summary>The caller is known but lacks a scope the operation requires.</summary>
    Forbidden = 102,

    /// <summary>No record carries the supplied identifier.</summary>
    NotFound = 103,

    /// <summary>The operation conflicts with the current state, including a concurrency clash.</summary>
    Conflict = 104,

    /// <summary>The request was well formed but a business rule refuses it.</summary>
    BusinessRuleViolation = 105,

    /// <summary>The caller exceeded a permitted rate.</summary>
    RateLimited = 106,

    /// <summary>An unhandled failure occurred.</summary>
    UnexpectedError = 500,

    /// <summary>A dependency the operation needs is unreachable.</summary>
    DependencyUnavailable = 501,
}
