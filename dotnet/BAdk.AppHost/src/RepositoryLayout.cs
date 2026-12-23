namespace BAdk.AppHost;

/// <summary>Locates the BAdk repository root from any directory inside it.</summary>
public static class RepositoryLayout
{
  /// <summary>The solution file that marks the repository root.</summary>
  public const string SolutionFile = "BAdk.slnx";

  /// <summary>The Blood workspace manifest expected alongside the solution.</summary>
  public const string WorkspaceManifest = "workspace.blood";

  /// <summary>Walks up from <paramref name="start"/> to the directory containing the solution.</summary>
  public static string FindRoot(string start)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(start);
    DirectoryInfo? directory = new(start);
    while (directory is not null)
    {
      if (File.Exists(Path.Combine(directory.FullName, SolutionFile))
          && File.Exists(Path.Combine(directory.FullName, WorkspaceManifest)))
      {
        return directory.FullName;
      }

      directory = directory.Parent;
    }

    throw new DirectoryNotFoundException(
      $"Could not locate {SolutionFile} and {WorkspaceManifest} above {start}.");
  }
}
