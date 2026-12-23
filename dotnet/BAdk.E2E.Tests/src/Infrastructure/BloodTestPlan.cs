namespace BAdk.E2E.Tests.Infrastructure;

/// <summary>Builds the exact <c>blood test</c> command line and environment contract for live storage E2E tests.</summary>
public static class BloodTestPlan
{
  public const string PostgresUrlEnv = "BADK_TEST_POSTGRES_URL";
  public const string RedisUrlEnv = "BADK_TEST_REDIS_URL";
  public const string NoVerdictCacheEnv = "BLOOD_NO_VERDICT_CACHE";
  public const string DefaultTarget = "pkg/badk_storage";
  public static readonly IReadOnlyList<string> DefaultFilters = ["live postgres", "live redis"];

  public static ProcessCommand CreateStorageConformanceCommand(
    string bloodExecutable,
    string repositoryRoot,
    string postgresUrl,
    string redisUrl,
    string? profile = null,
    string? target = null,
    IReadOnlyList<string>? filters = null,
    string? storeDirectory = null)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(bloodExecutable);
    ArgumentException.ThrowIfNullOrWhiteSpace(repositoryRoot);
    ArgumentException.ThrowIfNullOrWhiteSpace(postgresUrl);
    ArgumentException.ThrowIfNullOrWhiteSpace(redisUrl);

    string effectiveProfile = ResolveProfile(profile);
    string effectiveTarget = string.IsNullOrWhiteSpace(target) ? DefaultTarget : target.Trim();
    IReadOnlyList<string> effectiveFilters = filters is { Count: > 0 } ? filters : DefaultFilters;

    List<string> args = [];
    if (!string.IsNullOrWhiteSpace(storeDirectory))
    {
      args.Add("--db");
      args.Add(storeDirectory.Trim());
    }

    args.Add("test");
    args.Add(string.Equals(effectiveProfile, "dev", StringComparison.Ordinal) ? "--dev" : "--release");
    foreach (string filter in effectiveFilters)
    {
      if (!string.IsNullOrWhiteSpace(filter))
      {
        args.Add("-k");
        args.Add(filter.Trim());
      }
    }

    args.Add(effectiveTarget);

    Dictionary<string, string> env = new(StringComparer.Ordinal)
    {
      [PostgresUrlEnv] = postgresUrl,
      [RedisUrlEnv] = redisUrl,
      [NoVerdictCacheEnv] = "1"
    };

    return new ProcessCommand(bloodExecutable, args, repositoryRoot)
    {
      Environment = env
    };
  }

  public static string ResolveProfile(string? configuredProfile = null)
  {
    string? raw = configuredProfile ?? Environment.GetEnvironmentVariable("BADK_E2E_BLOOD_PROFILE");
    if (string.IsNullOrWhiteSpace(raw))
    {
      return "release";
    }

    string trimmed = raw.Trim();
    if (trimmed.Equals("release", StringComparison.OrdinalIgnoreCase))
    {
      return "release";
    }

    if (trimmed.Equals("dev", StringComparison.OrdinalIgnoreCase))
    {
      return "dev";
    }

    throw new ArgumentException(
      $"Unsupported Blood test profile '{raw}'. Expected 'release' or 'dev'.",
      nameof(configuredProfile));
  }

  public static IReadOnlyList<string> ResolveFilters(string? configuredFilters = null)
  {
    string? raw = configuredFilters ?? Environment.GetEnvironmentVariable("BADK_E2E_TEST_FILTERS");
    if (string.IsNullOrWhiteSpace(raw))
    {
      return DefaultFilters;
    }

    string[] parsed = raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    return parsed.Length > 0 ? parsed : DefaultFilters;
  }
}
