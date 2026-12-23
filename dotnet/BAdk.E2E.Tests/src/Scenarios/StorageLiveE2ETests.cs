using BAdk.E2E.Tests.Infrastructure;

namespace BAdk.E2E.Tests.Scenarios;

/// <summary>
/// Live PostgreSQL and Redis storage conformance tests orchestrated via .NET Aspire containers.
/// </summary>
[Collection(AspireTestGroup.Name)]
public sealed class StorageLiveE2ETests
{
  static readonly TimeSpan _bloodTestTimeout = TimeSpan.FromMinutes(15);

  readonly AspireEnvironment _environment;

  public StorageLiveE2ETests(AspireEnvironment environment)
  {
    _environment = environment;
  }

  [Fact]
  [Trait("Category", "E2E")]
  public async Task LivePostgresAndRedisConformanceSuitesPass()
  {
    await _environment.EnsureStartedAsync();

    string bloodExecutable = BloodCliLocator.FindBloodExecutable();
    string? target = Environment.GetEnvironmentVariable("BADK_E2E_BLOOD_TARGET");
    string? storeDirectory = Environment.GetEnvironmentVariable("BADK_E2E_BLOOD_DB");
    IReadOnlyList<string> filters = BloodTestPlan.ResolveFilters();

    ProcessCommand command = BloodTestPlan.CreateStorageConformanceCommand(
      bloodExecutable: bloodExecutable,
      repositoryRoot: _environment.RepositoryRoot,
      postgresUrl: _environment.PostgresUrl,
      redisUrl: _environment.RedisUrl,
      target: target,
      filters: filters,
      storeDirectory: storeDirectory);

    ProcessResult result = await ProcessRunner.RunAsync(command, _bloodTestTimeout);
    string safeOutput = Redaction.SafeTail(result.CombinedOutput);

    Assert.True(
      result.Succeeded,
      $"Blood live storage conformance failed ({command.Display}, exit={result.ExitCode}, timedOut={result.TimedOut}):\n{safeOutput}");

    bool parsed = BloodTestOutputParser.TryParseSummary(result.CombinedOutput, out BloodTestSummary summary);
    Assert.True(
      parsed,
      $"Could not parse Blood test summary from output of '{command.Display}':\n{safeOutput}");

    Assert.True(
      summary.Executed >= 2,
      $"Expected at least 2 live Postgres/Redis conformance tests to execute (not skipped or cached), but got {summary}:\n{safeOutput}");
    Assert.Equal(0, summary.Failed);
    Assert.Equal(0, summary.Skipped);
    Assert.Equal(0, summary.Refused);
    Assert.True(
      summary.Passed >= summary.Executed,
      $"Expected passed ({summary.Passed}) >= executed ({summary.Executed}) in {summary}:\n{safeOutput}");
  }
}
