using Cineaste.Common;
using Cineaste.MigrationService;
using Cineaste.Persistence;
using Cineaste.ServiceDefaults;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddNpgsqlDbContext<CineasteDbContext>(
    DatabaseConstants.DatabaseResource,
    null,
    options => options
        .UseNpgsql(sql => sql.MigrationsHistoryTable(DatabaseConstants.MigrationsTableName).EnableRetryOnFailure())
        .UseSnakeCaseNamingConvention());

builder.Services.AddHostedService<MigrationWorker>();

builder.Build().Run();
