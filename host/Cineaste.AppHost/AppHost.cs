using Cineaste.Common;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres", port: 5432)
    .WithImage("postgres", "19")
    .WithDataVolume()
    .WithPgAdmin(resource => resource.WithHostPort(15432))
    .WithLifetime(ContainerLifetime.Persistent);

var db = postgres.AddDatabase(DatabaseConstants.DatabaseResource, "cineaste");

var migrations = builder
    .AddDotnetProject("cineaste-migrations", "../../src/Cineaste.MigrationService/Cineaste.MigrationService.csproj")
    .WithReference(db)
    .WaitFor(db);

builder.AddDotnetProject("cineaste", "../../src/Cineaste/Cineaste.csproj")
    .WithReference(db)
    .WaitForCompletion(migrations);

builder.Build().Run();
