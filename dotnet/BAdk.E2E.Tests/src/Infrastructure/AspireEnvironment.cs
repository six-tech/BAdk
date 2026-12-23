using System.Text;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using BAdk.AppHost;
using Microsoft.Extensions.DependencyInjection;

namespace BAdk.E2E.Tests.Infrastructure;

/// <summary>
/// Starts <c>BAdk.AppHost</c> once per test run, waits for live PostgreSQL and Redis containers
/// to become healthy, and exposes canonical <c>postgres://</c> and <c>redis://</c> URLs.
/// </summary>
public sealed class AspireEnvironment : IAsyncLifetime, IDisposable
{
  static readonly TimeSpan _startupTimeout = TimeSpan.FromMinutes(10);

  readonly SemaphoreSlim _gate = new(1, 1);
  DistributedApplication? _app;
  string? _postgresUrl;
  string? _redisUrl;
  Exception? _startupFailure;

  public string RepositoryRoot { get; } = RepositoryLayout.FindRoot(AppContext.BaseDirectory);

  public DistributedApplication App =>
    _app ?? throw new InvalidOperationException("The BAdk Aspire AppHost has not been started.");

  public string PostgresUrl =>
    _postgresUrl ?? throw new InvalidOperationException("Call EnsureStartedAsync() before reading PostgresUrl.");

  public string RedisUrl =>
    _redisUrl ?? throw new InvalidOperationException("Call EnsureStartedAsync() before reading RedisUrl.");

  public async Task EnsureStartedAsync(CancellationToken cancellationToken = default)
  {
    await _gate.WaitAsync(cancellationToken);
    if (_startupFailure is not null)
    {
      _gate.Release();
      throw new InvalidOperationException("The BAdk Aspire AppHost failed to start earlier in this run.", _startupFailure);
    }

    try
    {
      if (_app is not null)
      {
        return;
      }

      using CancellationTokenSource startup = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      startup.CancelAfter(_startupTimeout);

      IDistributedApplicationTestingBuilder builder = await DistributedApplicationTestingBuilder
        .CreateAsync<Projects.BAdk_AppHost>([], startup.Token);
      builder.Configuration["DcpPublisher:WaitForResourceCleanup"] = "false";

      DistributedApplication app = await builder.BuildAsync(startup.Token);
      _app = app;
      await app.StartAsync(startup.Token);

      await WaitForHealthyAsync(StorageResources.PostgresServer, startup.Token);
      await WaitForHealthyAsync(StorageResources.PostgresDatabase, startup.Token);
      await WaitForHealthyAsync(StorageResources.RedisServer, startup.Token);

      string? rawPostgres = await app.GetConnectionStringAsync(StorageResources.PostgresDatabase, startup.Token);
      if (string.IsNullOrWhiteSpace(rawPostgres))
      {
        throw new InvalidOperationException(
          $"Aspire resource '{StorageResources.PostgresDatabase}' returned an empty connection string.");
      }

      string? rawRedis = await app.GetConnectionStringAsync(StorageResources.RedisServer, startup.Token);
      if (string.IsNullOrWhiteSpace(rawRedis))
      {
        throw new InvalidOperationException(
          $"Aspire resource '{StorageResources.RedisServer}' returned an empty connection string.");
      }

      _postgresUrl = ConnectionStringTranslator.ToPostgresUrl(rawPostgres, StorageResources.PostgresDatabaseName);
      _redisUrl = ConnectionStringTranslator.ToRedisUrl(rawRedis);
    }
    catch (Exception exception)
    {
      _startupFailure = exception;
      await StopAsync();
      throw;
    }
    finally
    {
      _gate.Release();
    }
  }

  public async Task WaitForHealthyAsync(string resource, CancellationToken cancellationToken)
  {
    using CancellationTokenSource race = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    Task healthy = App.ResourceNotifications.WaitForResourceHealthyAsync(resource, race.Token);
    Task<ResourceEvent> stopped = App.ResourceNotifications.WaitForResourceAsync(
      resource,
      resourceEvent => KnownResourceStates.TerminalStates.Contains(resourceEvent.Snapshot.State?.Text),
      race.Token);
    Task first = await Task.WhenAny(healthy, stopped);
    await race.CancelAsync();
    if (first == stopped && stopped.IsCompletedSuccessfully)
    {
      CustomResourceSnapshot snapshot = stopped.Result.Snapshot;
      throw new InvalidOperationException(
        $"Resource {resource} stopped in state {snapshot.State?.Text} with exit code {snapshot.ExitCode} before becoming healthy.\n{Redaction.SafeTail(await ResourceLogsAsync(resource))}");
    }

    await healthy;
  }

  public async Task<string> ResourceLogsAsync(string resource)
  {
    if (_app is null)
    {
      return string.Empty;
    }

    ResourceLoggerService logger = _app.Services.GetRequiredService<ResourceLoggerService>();
    StringBuilder logs = new();
    using CancellationTokenSource bound = new(TimeSpan.FromSeconds(10));
    try
    {
      await foreach (IReadOnlyList<LogLine> entries in logger.GetAllAsync(resource).WithCancellation(bound.Token))
      {
        foreach (LogLine entry in entries)
        {
          logs.AppendLine(entry.Content);
        }
      }
    }
    catch (OperationCanceledException)
    {
      logs.AppendLine("[log collection timed out]");
    }

    return logs.ToString();
  }

  public Task InitializeAsync() => Task.CompletedTask;

  public async Task DisposeAsync() => await StopAsync();

  public void Dispose() => _gate.Dispose();

  async Task StopAsync()
  {
    DistributedApplication? app = _app;
    _app = null;
    _postgresUrl = null;
    _redisUrl = null;
    if (app is null)
    {
      return;
    }

    using CancellationTokenSource stop = new(TimeSpan.FromMinutes(1));
    try
    {
      await app.StopAsync(stop.Token);
    }
    finally
    {
      await app.DisposeAsync();
    }
  }
}

/// <summary>Shared xUnit collection fixture holding one <see cref="AspireEnvironment"/> instance.</summary>
[CollectionDefinition(Name)]
public sealed class AspireTestGroup : ICollectionFixture<AspireEnvironment>
{
  public const string Name = "aspire";
}
