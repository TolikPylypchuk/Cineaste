using Cineaste.Common;
using Cineaste.MigrationService;
using Cineaste.Persistence;
using Cineaste.ServiceDefaults;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Npgsql;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddNpgsqlDataSource(DatabaseConstants.DatabaseResource);

builder.Services.AddDbContext<CineasteDbContext>((sp, options) =>
    options
        .UseNpgsql(
            sp.GetRequiredService<NpgsqlDataSource>(),
            sql => sql.MigrationsHistoryTable(DatabaseConstants.MigrationsTableName).EnableRetryOnFailure())
        .UseSnakeCaseNamingConvention());

builder.EnrichNpgsqlDbContext<CineasteDbContext>();

builder.Services.AddSingleton<HangfireInitializer>();

builder.Services.AddHostedService<MigrationWorker>();

var host = builder.Build();

host.Services.GetRequiredService<HangfireInitializer>().InitializeHangfire();

host.Run();
