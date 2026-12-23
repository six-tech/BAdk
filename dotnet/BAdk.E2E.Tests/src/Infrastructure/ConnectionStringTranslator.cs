using System.Globalization;
using System.Text;

namespace BAdk.E2E.Tests.Infrastructure;

/// <summary>
/// Translates Aspire / .NET connection strings into canonical URIs accepted by Blood's
/// <c>pkg/pg.Config.from_url</c> and <c>pkg/redis.Config.from_url</c>.
/// </summary>
public static class ConnectionStringTranslator
{
  /// <summary>
  /// Converts an Npgsql/ADO.NET PostgreSQL connection string (or existing <c>postgres://</c> URI)
  /// into a <c>postgres://</c> URI accepted by <c>pkg/pg.Config.from_url</c>.
  /// </summary>
  public static string ToPostgresUrl(string connectionString, string defaultDatabase = "badk_test")
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
    string trimmed = connectionString.Trim();
    if (trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
        || trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
    {
      return trimmed;
    }

    string? host = null;
    ushort port = 5432;
    string? user = null;
    string? password = null;
    string? database = null;
    string sslMode = "disable";
    string? applicationName = null;
    int? connectTimeoutSeconds = null;

    foreach (string segment in SplitSemicolonSegments(trimmed))
    {
      int eq = segment.IndexOf('=');
      if (eq <= 0)
      {
        continue;
      }

      string key = segment[..eq].Trim();
      string value = Unquote(segment[(eq + 1)..].Trim());

      if (key.Equals("Host", StringComparison.OrdinalIgnoreCase)
          || key.Equals("Server", StringComparison.OrdinalIgnoreCase)
          || key.Equals("Data Source", StringComparison.OrdinalIgnoreCase))
      {
        host = value;
      }
      else if (key.Equals("Port", StringComparison.OrdinalIgnoreCase))
      {
        if (!ushort.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out ushort parsedPort)
            || parsedPort == 0)
        {
          throw new FormatException($"Invalid PostgreSQL port '{value}'.");
        }

        port = parsedPort;
      }
      else if (key.Equals("Username", StringComparison.OrdinalIgnoreCase)
               || key.Equals("User Id", StringComparison.OrdinalIgnoreCase)
               || key.Equals("User", StringComparison.OrdinalIgnoreCase)
               || key.Equals("UID", StringComparison.OrdinalIgnoreCase))
      {
        user = value;
      }
      else if (key.Equals("Password", StringComparison.OrdinalIgnoreCase)
               || key.Equals("Pwd", StringComparison.OrdinalIgnoreCase))
      {
        password = value;
      }
      else if (key.Equals("Database", StringComparison.OrdinalIgnoreCase)
               || key.Equals("Initial Catalog", StringComparison.OrdinalIgnoreCase)
               || key.Equals("DB", StringComparison.OrdinalIgnoreCase))
      {
        database = value;
      }
      else if (key.Equals("SSL Mode", StringComparison.OrdinalIgnoreCase)
               || key.Equals("SslMode", StringComparison.OrdinalIgnoreCase))
      {
        sslMode = NormalizePostgresSslMode(value);
      }
      else if (key.Equals("Application Name", StringComparison.OrdinalIgnoreCase))
      {
        applicationName = value;
      }
      else if (key.Equals("Timeout", StringComparison.OrdinalIgnoreCase)
               && int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int seconds)
               && seconds > 0)
      {
        connectTimeoutSeconds = seconds;
      }
    }

    if (string.IsNullOrWhiteSpace(host))
    {
      throw new FormatException("PostgreSQL connection string is missing a Host/Server entry.");
    }

    if (string.IsNullOrWhiteSpace(user))
    {
      throw new FormatException("PostgreSQL connection string is missing a Username/User Id entry.");
    }

    string effectiveDatabase = string.IsNullOrWhiteSpace(database) ? defaultDatabase : database;
    StringBuilder uri = new("postgres://");
    uri.Append(Uri.EscapeDataString(user));
    if (!string.IsNullOrEmpty(password))
    {
      uri.Append(':');
      uri.Append(Uri.EscapeDataString(password));
    }

    uri.Append('@');
    uri.Append(FormatHostForUri(host));
    uri.Append(':');
    uri.Append(port.ToString(CultureInfo.InvariantCulture));
    uri.Append('/');
    uri.Append(Uri.EscapeDataString(effectiveDatabase));

    List<string> queryParams = [$"sslmode={sslMode}"];
    if (!string.IsNullOrWhiteSpace(applicationName))
    {
      queryParams.Add($"application_name={Uri.EscapeDataString(applicationName)}");
    }

    if (connectTimeoutSeconds.HasValue)
    {
      queryParams.Add($"connect_timeout={connectTimeoutSeconds.Value.ToString(CultureInfo.InvariantCulture)}");
    }

    uri.Append('?');
    uri.Append(string.Join('&', queryParams));
    return uri.ToString();
  }

  /// <summary>
  /// Converts a StackExchange.Redis configuration string (or existing <c>redis://</c> / <c>rediss://</c> URI)
  /// into a URI accepted by <c>pkg/redis.Config.from_url</c>.
  /// </summary>
  public static string ToRedisUrl(string connectionString)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
    string trimmed = connectionString.Trim();
    if (trimmed.StartsWith("redis://", StringComparison.OrdinalIgnoreCase)
        || trimmed.StartsWith("rediss://", StringComparison.OrdinalIgnoreCase))
    {
      return trimmed;
    }

    string? host = null;
    ushort port = 6379;
    string? username = null;
    string? password = null;
    bool useTls = false;
    uint? database = null;
    string? clientName = null;

    foreach (string rawToken in trimmed.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
      int eq = rawToken.IndexOf('=');
      if (eq < 0)
      {
        if (host is null)
        {
          (host, port) = ParseHostAndPort(rawToken, defaultPort: 6379);
        }

        continue;
      }

      string key = rawToken[..eq].Trim();
      string value = rawToken[(eq + 1)..].Trim();
      if (key.Equals("password", StringComparison.OrdinalIgnoreCase))
      {
        password = value;
      }
      else if (key.Equals("user", StringComparison.OrdinalIgnoreCase))
      {
        username = value;
      }
      else if (key.Equals("ssl", StringComparison.OrdinalIgnoreCase)
               && bool.TryParse(value, out bool parsedSsl))
      {
        useTls = parsedSsl;
      }
      else if (key.Equals("defaultDatabase", StringComparison.OrdinalIgnoreCase))
      {
        if (!uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out uint parsedDb))
        {
          throw new FormatException($"Invalid Redis defaultDatabase '{value}'.");
        }

        database = parsedDb;
      }
      else if (key.Equals("name", StringComparison.OrdinalIgnoreCase))
      {
        clientName = value;
      }
    }

    if (string.IsNullOrWhiteSpace(host))
    {
      throw new FormatException("Redis connection string is missing an endpoint host.");
    }

    StringBuilder uri = new(useTls ? "rediss://" : "redis://");
    bool hasUser = !string.IsNullOrEmpty(username);
    bool hasPassword = !string.IsNullOrEmpty(password);
    if (hasUser && hasPassword)
    {
      uri.Append(Uri.EscapeDataString(username!));
      uri.Append(':');
      uri.Append(Uri.EscapeDataString(password!));
      uri.Append('@');
    }
    else if (hasPassword)
    {
      uri.Append(':');
      uri.Append(Uri.EscapeDataString(password!));
      uri.Append('@');
    }
    else if (hasUser)
    {
      uri.Append(Uri.EscapeDataString(username!));
      uri.Append('@');
    }

    uri.Append(FormatHostForUri(host));
    uri.Append(':');
    uri.Append(port.ToString(CultureInfo.InvariantCulture));

    if (database.HasValue)
    {
      uri.Append('/');
      uri.Append(database.Value.ToString(CultureInfo.InvariantCulture));
    }

    if (!string.IsNullOrWhiteSpace(clientName))
    {
      uri.Append("?client_name=");
      uri.Append(Uri.EscapeDataString(clientName));
    }

    return uri.ToString();
  }

  static string NormalizePostgresSslMode(string raw)
  {
    if (raw.Equals("Disable", StringComparison.OrdinalIgnoreCase))
    {
      return "disable";
    }

    if (raw.Equals("Prefer", StringComparison.OrdinalIgnoreCase)
        || raw.Equals("Allow", StringComparison.OrdinalIgnoreCase))
    {
      return "prefer";
    }

    if (raw.Equals("Require", StringComparison.OrdinalIgnoreCase))
    {
      return "require";
    }

    if (raw.Equals("VerifyFull", StringComparison.OrdinalIgnoreCase)
        || raw.Equals("Verify-Full", StringComparison.OrdinalIgnoreCase))
    {
      return "verify-full";
    }

    throw new FormatException($"Unsupported PostgreSQL SSL Mode '{raw}' for pkg/pg.Config.from_url.");
  }

  static (string Host, ushort Port) ParseHostAndPort(string endpoint, ushort defaultPort)
  {
    string trimmed = endpoint.Trim();
    if (trimmed.StartsWith('['))
    {
      int closing = trimmed.IndexOf(']');
      if (closing <= 1)
      {
        throw new FormatException($"Invalid bracketed IPv6 endpoint '{endpoint}'.");
      }

      string ipv6Host = trimmed[1..closing];
      if (closing + 1 == trimmed.Length)
      {
        return (ipv6Host, defaultPort);
      }

      if (trimmed[closing + 1] != ':')
      {
        throw new FormatException($"Invalid IPv6 endpoint separator in '{endpoint}'.");
      }

      return (ipv6Host, ParsePort(trimmed[(closing + 2)..], endpoint));
    }

    int colon = trimmed.LastIndexOf(':');
    if (colon < 0)
    {
      return (trimmed, defaultPort);
    }

    if (trimmed.IndexOf(':') != colon)
    {
      // Unbracketed IPv6 literal without port.
      return (trimmed, defaultPort);
    }

    string hostPart = trimmed[..colon].Trim();
    string portPart = trimmed[(colon + 1)..].Trim();
    return (hostPart, ParsePort(portPart, endpoint));
  }

  static ushort ParsePort(string rawPort, string endpoint)
  {
    if (!ushort.TryParse(rawPort, NumberStyles.None, CultureInfo.InvariantCulture, out ushort port) || port == 0)
    {
      throw new FormatException($"Invalid port '{rawPort}' in endpoint '{endpoint}'.");
    }

    return port;
  }

  static string FormatHostForUri(string host)
  {
    string trimmed = host.Trim();
    if (trimmed.Contains(':', StringComparison.Ordinal)
        && !(trimmed.StartsWith('[') && trimmed.EndsWith(']')))
    {
      return $"[{trimmed}]";
    }

    return trimmed;
  }

  static IEnumerable<string> SplitSemicolonSegments(string input)
  {
    StringBuilder current = new();
    char quote = '\0';
    foreach (char ch in input)
    {
      if (quote != '\0')
      {
        current.Append(ch);
        if (ch == quote)
        {
          quote = '\0';
        }
      }
      else if (ch is '"' or '\'')
      {
        quote = ch;
        current.Append(ch);
      }
      else if (ch == ';')
      {
        if (current.Length > 0)
        {
          yield return current.ToString();
          current.Clear();
        }
      }
      else
      {
        current.Append(ch);
      }
    }

    if (current.Length > 0)
    {
      yield return current.ToString();
    }
  }

  static string Unquote(string value)
  {
    if (value.Length >= 2
        && ((value.StartsWith('"') && value.EndsWith('"'))
            || (value.StartsWith('\'') && value.EndsWith('\''))))
    {
      return value[1..^1];
    }

    return value;
  }
}
