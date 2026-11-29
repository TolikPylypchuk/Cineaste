using Cineaste.Common;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres", port: 5432)
    .WithContainerName("cineaste-postgres")
    .WithImage("postgres", "19")
    .WithDataVolume("cineaste-postgres-data")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin(pgAdmin => pgAdmin
        .WithHostPort(15432)
        .WithContainerName("cineaste-pgadmin")
        .WithLifetime(ContainerLifetime.Persistent));

var db = postgres.AddDatabase(DatabaseConstants.DatabaseResource, "cineaste");

var migrations = builder
    .AddDotnetProject("cineaste-migrations", "../Cineaste.MigrationService/Cineaste.MigrationService.csproj")
    .WithReference(db)
    .WaitFor(db);

builder.AddDotnetProject("cineaste", "../Cineaste/Cineaste.csproj")
    .WithReference(db)
    .WaitForCompletion(migrations);

builder.Build().Run();
