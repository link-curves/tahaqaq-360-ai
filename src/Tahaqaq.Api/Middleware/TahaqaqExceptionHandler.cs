using Microsoft.AspNetCore.Diagnostics;
using Tahaqaq.Api.Helpers;
using Tahaqaq.Core.Shared.Exceptions;

namespace Tahaqaq.Api.Middleware;

/// <summary>
/// The single place where a <see cref="TahaqaqException"/> becomes a clean error answer
/// (a standard "problem details" JSON). Other errors are left to the default 500 handler.
/// Example: <c>NotFound</c> thrown in a manager becomes a 404 with the message as "detail".
/// </summary>
public sealed class TahaqaqExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    /// <summary>Writes the error answer when the exception is ours; returns false otherwise.</summary>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not TahaqaqException tahaqaqException)
        {
            return false;
        }

        httpContext.Response.StatusCode = ErrorStatusHelper.ToHttpStatus(tahaqaqException.Code);
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = httpContext.Response.StatusCode,
                Title = tahaqaqException.Code.ToString(),
                Detail = tahaqaqException.Message,
            },
        });
    }
}
