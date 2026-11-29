using Cineaste.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cineaste.MigrationService;

public class MigrationWorker(IServiceProvider sp, IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CineasteDbContext>();
        await db.Database.MigrateAsync(ct);
        lifetime.StopApplication();
    }
}
