var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("cineaste-db", "cineaste");

builder.AddDotnetProject("cineaste", "../../src/Cineaste/Cineaste.csproj")
    .WithReference(db);

builder.Build().Run();
