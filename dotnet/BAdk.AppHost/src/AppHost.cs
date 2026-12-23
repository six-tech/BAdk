using BAdk.AppHost;

// Compose the BAdk Aspire storage test graph with ephemeral PostgreSQL and Redis containers.
IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresServerResource> postgres = builder
  .AddPostgres(StorageResources.PostgresServer)
  .WithImageTag(StorageResources.PostgresImageTag);

postgres.AddDatabase(StorageResources.PostgresDatabase, databaseName: StorageResources.PostgresDatabaseName);

builder
  .AddRedis(StorageResources.RedisServer)
  .WithImageTag(StorageResources.RedisImageTag);

await builder.Build().RunAsync();
