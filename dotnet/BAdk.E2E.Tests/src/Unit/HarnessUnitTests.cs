using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using BAdk.AppHost;
using BAdk.E2E.Tests.Infrastructure;

namespace BAdk.E2E.Tests.Unit;

/// <summary>Offline unit tests verifying repository discovery, URI translation, Blood CLI discovery, and output parsing.</summary>
public sealed class HarnessUnitTests
{
  [Fact]
  [Trait("Category", "Unit")]
  public void RepositoryLayoutFindsSolutionAndWorkspaceRoot()
  {
    string root = RepositoryLayout.FindRoot(AppContext.BaseDirectory);
    Assert.True(File.Exists(Path.Combine(root, RepositoryLayout.SolutionFile)));
    Assert.True(File.Exists(Path.Combine(root, RepositoryLayout.WorkspaceManifest)));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void RepositoryLayoutThrowsWhenOutsideWorkspace()
  {
    string tempDir = Path.Combine(Path.GetTempPath(), $"badk-layout-missing-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempDir);
    try
    {
      Assert.Throws<DirectoryNotFoundException>(() => RepositoryLayout.FindRoot(tempDir));
    }
    finally
    {
      Directory.Delete(tempDir, recursive: true);
    }
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void ToPostgresUrlTranslatesAspireAdoNetConnectionString()
  {
    string raw = "Host=localhost;Port=54321;Username=postgres;Password=p@ss+word/123=;Database=badk_test;Include Error Detail=true";
    string url = ConnectionStringTranslator.ToPostgresUrl(raw);

    Assert.Equal(
      "postgres://postgres:p%40ss%2Bword%2F123%3D@localhost:54321/badk_test?sslmode=disable",
      url);
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void ToPostgresUrlHandlesAliasesSslModesIpv6AndPassthrough()
  {
    string ipv6 = ConnectionStringTranslator.ToPostgresUrl(
      "Server=::1;User Id=admin;Database=custom_db;SSL Mode=Prefer;Application Name=badk e2e;Timeout=15");
    Assert.Equal(
      "postgres://admin@[::1]:5432/custom_db?sslmode=prefer&application_name=badk%20e2e&connect_timeout=15",
      ipv6);

    string passthrough = "postgres://postgres:secret@127.0.0.1:5432/badk_test?sslmode=disable";
    Assert.Equal(passthrough, ConnectionStringTranslator.ToPostgresUrl(passthrough));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void ToPostgresUrlRejectsMissingHostUserOrInvalidPort()
  {
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToPostgresUrl("Username=postgres;Database=badk_test"));
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToPostgresUrl("Host=localhost;Database=badk_test"));
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToPostgresUrl("Host=localhost;Port=0;Username=postgres"));
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToPostgresUrl("Host=localhost;Username=postgres;SSL Mode=VerifyCA"));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void ToRedisUrlTranslatesAspireStackExchangeConnectionString()
  {
    string withPassword = ConnectionStringTranslator.ToRedisUrl("localhost:54322,password=abc+def/123=");
    Assert.Equal("redis://:abc%2Bdef%2F123%3D@localhost:54322", withPassword);

    string passwordless = ConnectionStringTranslator.ToRedisUrl("127.0.0.1:6379");
    Assert.Equal("redis://127.0.0.1:6379", passwordless);

    string full = ConnectionStringTranslator.ToRedisUrl(
      "[::1]:6380,user=default,password=s3cr3t=,ssl=true,defaultDatabase=2,name=badk-e2e,abortConnect=false");
    Assert.Equal("rediss://default:s3cr3t%3D@[::1]:6380/2?client_name=badk-e2e", full);

    string passthrough = "redis://127.0.0.1:6379";
    Assert.Equal(passthrough, ConnectionStringTranslator.ToRedisUrl(passthrough));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void ToRedisUrlRejectsInvalidEndpoints()
  {
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToRedisUrl("password=only"));
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToRedisUrl("localhost:0"));
    Assert.Throws<FormatException>(() => ConnectionStringTranslator.ToRedisUrl("localhost:6379,defaultDatabase=abc"));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void BloodCliLocatorResolvesExplicitPathEnvironmentAndFallbacks()
  {
    string explicitResult = BloodCliLocator.FindInPaths(
      explicitPath: "/custom/blood",
      pathEnvironment: null,
      fallbackCandidates: [],
      fileExists: path => string.Equals(path, "/custom/blood", StringComparison.Ordinal),
      isWindows: false);
    Assert.Equal("/custom/blood", explicitResult);

    string winPath = Path.Combine("tools", "blood", "blood.exe");
    string winResult = BloodCliLocator.FindInPaths(
      explicitPath: null,
      pathEnvironment: $"{Path.Combine("other", "bin")};{Path.Combine("tools", "blood")}",
      fallbackCandidates: [],
      fileExists: path => string.Equals(path, winPath, StringComparison.Ordinal),
      isWindows: true);
    Assert.Equal(winPath, winResult);

    string posixFallback = Path.Combine("home", ".blood", "bin", "blood");
    string fallbackResult = BloodCliLocator.FindInPaths(
      explicitPath: null,
      pathEnvironment: "/usr/bin:/bin",
      fallbackCandidates: [posixFallback],
      fileExists: path => string.Equals(path, posixFallback, StringComparison.Ordinal),
      isWindows: false);
    Assert.Equal(posixFallback, fallbackResult);

    Assert.Throws<FileNotFoundException>(() => BloodCliLocator.FindInPaths(
      explicitPath: null,
      pathEnvironment: "/usr/bin",
      fallbackCandidates: [],
      fileExists: _ => false,
      isWindows: false));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void BloodCliLocatorDiscoversInstalledBloodOnHost()
  {
    string executable = BloodCliLocator.FindBloodExecutable();
    Assert.True(File.Exists(executable), $"Expected discovered Blood CLI at '{executable}' to exist.");
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void BloodTestOutputParserParsesStandardAndCachedSummaries()
  {
    string sample = """
      query-v2 test scope=reaching
      ok listed=0 picked=25 executed=25 passed=25 failed=0 skipped=0 refused=0
      """;
    Assert.True(BloodTestOutputParser.TryParseSummary(sample, out BloodTestSummary summary));
    Assert.Equal(new BloodTestSummary(0, 25, 25, 25, 0, 0, 0, 0), summary);

    string cachedSample = "ok listed=0 picked=10 executed=4 passed=10 failed=0 skipped=0 refused=0 cached=6";
    Assert.True(BloodTestOutputParser.TryParseSummary(cachedSample, out BloodTestSummary cached));
    Assert.Equal(4, cached.Executed);
    Assert.Equal(6, cached.Cached);

    Assert.False(BloodTestOutputParser.TryParseSummary("no summary here", out _));
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void BloodTestPlanCreatesExpectedConformanceCommandContract()
  {
    ProcessCommand command = BloodTestPlan.CreateStorageConformanceCommand(
      bloodExecutable: "blood",
      repositoryRoot: "repo",
      postgresUrl: "postgres://postgres:pw@localhost:54321/badk_test?sslmode=disable",
      redisUrl: "redis://:pw@localhost:54322",
      storeDirectory: ".blood/e2e-test");

    Assert.Equal(
      ["--db", ".blood/e2e-test", "test", "--release", "-k", "live postgres", "-k", "live redis", "pkg/badk_storage"],
      command.Arguments);
    Assert.Equal("postgres://postgres:pw@localhost:54321/badk_test?sslmode=disable", command.Environment[BloodTestPlan.PostgresUrlEnv]);
    Assert.Equal("redis://:pw@localhost:54322", command.Environment[BloodTestPlan.RedisUrlEnv]);
    Assert.Equal("1", command.Environment[BloodTestPlan.NoVerdictCacheEnv]);
  }

  [Fact]
  [Trait("Category", "Unit")]
  public async Task AppHostDeclaresPostgresDatabaseAndRedisResources()
  {
    IDistributedApplicationTestingBuilder builder = await DistributedApplicationTestingBuilder
      .CreateAsync<Projects.BAdk_AppHost>();

    PostgresServerResource postgres = Assert.IsType<PostgresServerResource>(
      Assert.Single(builder.Resources, r => string.Equals(r.Name, StorageResources.PostgresServer, StringComparison.Ordinal)));
    PostgresDatabaseResource database = Assert.IsType<PostgresDatabaseResource>(
      Assert.Single(builder.Resources, r => string.Equals(r.Name, StorageResources.PostgresDatabase, StringComparison.Ordinal)));
    RedisResource redis = Assert.IsType<RedisResource>(
      Assert.Single(builder.Resources, r => string.Equals(r.Name, StorageResources.RedisServer, StringComparison.Ordinal)));

    Assert.Same(postgres, database.Parent);
    Assert.Equal(StorageResources.PostgresDatabaseName, database.DatabaseName);

    ContainerImageAnnotation pgImage = Assert.Single(postgres.Annotations.OfType<ContainerImageAnnotation>());
    Assert.Equal(StorageResources.PostgresImageTag, pgImage.Tag);

    ContainerImageAnnotation redisImage = Assert.Single(redis.Annotations.OfType<ContainerImageAnnotation>());
    Assert.Equal(StorageResources.RedisImageTag, redisImage.Tag);
  }

  [Fact]
  [Trait("Category", "Unit")]
  public void RedactionMasksPostgresAndRedisCredentials()
  {
    string redacted = Redaction.Redact(
      "pg=postgres://postgres:secret123@localhost:5432/badk_test redis=redis://:rpass456@localhost:6379 raw=Host=localhost;Password=adoSecret;");
    Assert.DoesNotContain("secret123", redacted, StringComparison.Ordinal);
    Assert.DoesNotContain("rpass456", redacted, StringComparison.Ordinal);
    Assert.DoesNotContain("adoSecret", redacted, StringComparison.Ordinal);
  }
}
