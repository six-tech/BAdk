using System.Globalization;
using System.Text.RegularExpressions;

namespace BAdk.E2E.Tests.Infrastructure;

/// <summary>Structured verdict counts parsed from <c>blood test</c> summary output.</summary>
public sealed record BloodTestSummary(
  int Listed,
  int Picked,
  int Executed,
  int Passed,
  int Failed,
  int Skipped,
  int Refused,
  int Cached);

/// <summary>Parses summary lines emitted by <c>blood test</c>.</summary>
public static partial class BloodTestOutputParser
{
  /// <summary>Extracts the final <c>blood test</c> verdict summary line from stdout/stderr.</summary>
  public static bool TryParseSummary(string output, out BloodTestSummary summary)
  {
    summary = default!;
    if (string.IsNullOrWhiteSpace(output))
    {
      return false;
    }

    MatchCollection matches = SummaryLineRegex().Matches(output);
    if (matches.Count == 0)
    {
      return false;
    }

    Match last = matches[^1];
    int cached = last.Groups["cached"].Success
      ? int.Parse(last.Groups["cached"].Value, CultureInfo.InvariantCulture)
      : 0;

    summary = new BloodTestSummary(
      Listed: int.Parse(last.Groups["listed"].Value, CultureInfo.InvariantCulture),
      Picked: int.Parse(last.Groups["picked"].Value, CultureInfo.InvariantCulture),
      Executed: int.Parse(last.Groups["executed"].Value, CultureInfo.InvariantCulture),
      Passed: int.Parse(last.Groups["passed"].Value, CultureInfo.InvariantCulture),
      Failed: int.Parse(last.Groups["failed"].Value, CultureInfo.InvariantCulture),
      Skipped: int.Parse(last.Groups["skipped"].Value, CultureInfo.InvariantCulture),
      Refused: int.Parse(last.Groups["refused"].Value, CultureInfo.InvariantCulture),
      Cached: cached);
    return true;
  }

  [GeneratedRegex(
    @"listed=(?<listed>\d+)\s+picked=(?<picked>\d+)\s+executed=(?<executed>\d+)\s+passed=(?<passed>\d+)\s+failed=(?<failed>\d+)\s+skipped=(?<skipped>\d+)\s+refused=(?<refused>\d+)(?:\s+cached=(?<cached>\d+))?",
    RegexOptions.CultureInvariant)]
  private static partial Regex SummaryLineRegex();
}
