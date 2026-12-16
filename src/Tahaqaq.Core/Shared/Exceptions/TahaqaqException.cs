using Tahaqaq.Core.Shared.Constants;

namespace Tahaqaq.Core.Shared.Exceptions;

/// <summary>
/// The only exception our own code throws. It carries an <see cref="ErrorCode"/> so the
/// API can answer with the right status and a clear message.
/// Example: <c>throw new TahaqaqException(ErrorCode.NotFound, "No fact-check with slug 'x'.")</c> answers 404.
/// </summary>
public sealed class TahaqaqException(ErrorCode code, string message) : Exception(message)
{
    /// <summary>What kind of failure this is.</summary>
    public ErrorCode Code { get; } = code;
}
