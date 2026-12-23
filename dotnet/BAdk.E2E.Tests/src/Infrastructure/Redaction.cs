using System.Text.RegularExpressions;

namespace BAdk.E2E.Tests.Infrastructure;

/// <summary>Redacts credentials from connection strings and diagnostics and bounds output length.</summary>
public static partial class Redaction
{
  public const int MaximumCharacters = 32 * 1024;

  public static string Redact(string? value)
  {
    if (string.IsNullOrEmpty(value))
    {
      return string.Empty;
    }

    string redacted = UrlUserInfo().Replace(value, "$1[REDACTED]@");
    redacted = KeyValuePassword().Replace(redacted, "$1[REDACTED]");
    redacted = AuthorizationHeader().Replace(redacted, "$1[REDACTED]");
    return BearerToken().Replace(redacted, "$1[REDACTED]");
  }

  public static string SafeTail(string? value, int maximum = MaximumCharacters)
  {
    string redacted = Redact(value);
    return redacted.Length <= maximum ? redacted : redacted[^maximum..];
  }

  [GeneratedRegex(@"(?i)([a-z][a-z0-9+.-]*://)[^/\s@:'""]*:[^/\s@'""]+@")]
  private static partial Regex UrlUserInfo();

  [GeneratedRegex(@"(?i)\b((?:password|pwd)\s*=\s*)[^;,\r\n""']+")]
  private static partial Regex KeyValuePassword();

  [GeneratedRegex(@"(?i)(authorization""?\s*[:=]\s*""?)[^\r\n""]+")]
  private static partial Regex AuthorizationHeader();

  [GeneratedRegex(@"(?i)(bearer\s+)[A-Za-z0-9._~+/=-]+")]
  private static partial Regex BearerToken();
}
