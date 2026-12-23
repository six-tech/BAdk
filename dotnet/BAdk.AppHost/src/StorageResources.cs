namespace BAdk.AppHost;

/// <summary>Canonical Aspire resource names and container tags for BAdk storage E2E tests.</summary>
public static class StorageResources
{
  /// <summary>PostgreSQL server resource name in the Aspire graph.</summary>
  public const string PostgresServer = "postgres";

  /// <summary>PostgreSQL database resource name in the Aspire graph.</summary>
  public const string PostgresDatabase = "badk-db";

  /// <summary>Actual PostgreSQL database name created inside the container.</summary>
  public const string PostgresDatabaseName = "badk_test";

  /// <summary>PostgreSQL container image tag.</summary>
  public const string PostgresImageTag = "17-alpine";

  /// <summary>Redis server resource name in the Aspire graph.</summary>
  public const string RedisServer = "redis";

  /// <summary>Redis container image tag.</summary>
  public const string RedisImageTag = "7-alpine";
}
