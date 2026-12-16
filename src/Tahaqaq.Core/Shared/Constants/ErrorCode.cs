namespace Tahaqaq.Core.Shared.Constants;

/// <summary>
/// Every kind of failure the platform reports on purpose. The API turns each one
/// into an HTTP status in one mapping table. Example: <see cref="NotFound"/> becomes 404.
/// </summary>
public enum ErrorCode
{
    /// <summary>The thing asked for does not exist, e.g. an unknown fact-check slug.</summary>
    NotFound,

    /// <summary>The request is badly formed or breaks a rule, e.g. publishing with no source.</summary>
    InvalidInput,

    /// <summary>The user is logged in but their role does not allow this action.</summary>
    Forbidden,

    /// <summary>The action clashes with the current state, e.g. publishing twice.</summary>
    Conflict,
}
