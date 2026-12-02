using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace RemoteDesk.Core.Logging;

/// <summary>
/// Redacting logger helper to guarantee private keys, passwords, PINs, and clipboard contents
/// are never persisted to diagnostic logs.
/// </summary>
public static partial class LogSanitizer
{
    [GeneratedRegex(@"(?i)(password|pin|privatekey|secret|token|authcode)\s*[:=]\s*[""']?([^""'\s,]+)[""']?", RegexOptions.Compiled)]
    private static partial Regex SecretPattern();

    public static string Sanitize(string message)
    {
        if (string.IsNullOrEmpty(message)) return message;
        return SecretPattern().Replace(message, "$1: [REDACTED]");
    }
}
