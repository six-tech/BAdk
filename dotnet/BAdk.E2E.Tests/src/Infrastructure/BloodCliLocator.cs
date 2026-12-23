namespace BAdk.E2E.Tests.Infrastructure;

/// <summary>Discovers the Blood CLI executable across Windows, Linux, and macOS environments.</summary>
public static class BloodCliLocator
{
  public const string ExplicitPathEnvironmentVariable = "BADK_BLOOD_BIN";

  /// <summary>Locates the <c>blood</c> CLI binary on the current machine.</summary>
  public static string FindBloodExecutable()
  {
    string? explicitPath = Environment.GetEnvironmentVariable(ExplicitPathEnvironmentVariable);
    string? pathEnv = Environment.GetEnvironmentVariable("PATH");
    List<string> fallbacks = BuildStandardFallbacks(OperatingSystem.IsWindows());
    return FindInPaths(explicitPath, pathEnv, fallbacks, File.Exists, OperatingSystem.IsWindows());
  }

  /// <summary>Pure lookup helper supporting deterministic cross-platform unit testing.</summary>
  public static string FindInPaths(
    string? explicitPath,
    string? pathEnvironment,
    IEnumerable<string> fallbackCandidates,
    Func<string, bool> fileExists,
    bool isWindows)
  {
    ArgumentNullException.ThrowIfNull(fallbackCandidates);
    ArgumentNullException.ThrowIfNull(fileExists);

    if (!string.IsNullOrWhiteSpace(explicitPath))
    {
      string trimmed = explicitPath.Trim();
      if (fileExists(trimmed))
      {
        return trimmed;
      }

      throw new FileNotFoundException(
        $"Blood CLI configured via {ExplicitPathEnvironmentVariable} was not found at '{trimmed}'.",
        trimmed);
    }

    string[] executableNames = isWindows ? ["blood.exe", "blood"] : ["blood"];
    if (!string.IsNullOrWhiteSpace(pathEnvironment))
    {
      char separator = isWindows ? ';' : ':';
      foreach (string rawEntry in pathEnvironment.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
      {
        string directory = rawEntry.Trim('"');
        if (string.IsNullOrWhiteSpace(directory))
        {
          continue;
        }

        foreach (string name in executableNames)
        {
          string candidate = Path.Combine(directory, name);
          if (fileExists(candidate))
          {
            return candidate;
          }
        }
      }
    }

    foreach (string candidate in fallbackCandidates)
    {
      if (!string.IsNullOrWhiteSpace(candidate) && fileExists(candidate))
      {
        return candidate;
      }
    }

    throw new FileNotFoundException(
      $"Could not locate the Blood CLI executable. Ensure 'blood' is on PATH or set {ExplicitPathEnvironmentVariable}.");
  }

  static List<string> BuildStandardFallbacks(bool isWindows)
  {
    List<string> candidates = [];
    string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    if (isWindows)
    {
      string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
      if (!string.IsNullOrWhiteSpace(localAppData))
      {
        candidates.Add(Path.Combine(localAppData, "Programs", "Blood", "bin", "blood.exe"));
      }

      if (!string.IsNullOrWhiteSpace(userProfile))
      {
        candidates.Add(Path.Combine(userProfile, ".blood", "bin", "blood.exe"));
      }
    }
    else if (!string.IsNullOrWhiteSpace(userProfile))
    {
      candidates.Add(Path.Combine(userProfile, ".blood", "bin", "blood"));
    }

    return candidates;
  }
}
