using Tahaqaq.Core.Shared.Constants;

namespace Tahaqaq.Api.Helpers;

/// <summary>
/// One mapping table from our error codes to HTTP statuses, so every endpoint answers the same way.
/// Example: <see cref="ErrorCode.Conflict"/> becomes 409.
/// </summary>
public static class ErrorStatusHelper
{
    /// <summary>Returns the HTTP status for an error code.</summary>
    public static int ToHttpStatus(ErrorCode code) => code switch
    {
        ErrorCode.NotFound => StatusCodes.Status404NotFound,
        ErrorCode.InvalidInput => StatusCodes.Status400BadRequest,
        ErrorCode.Forbidden => StatusCodes.Status403Forbidden,
        ErrorCode.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError,
    };
}
