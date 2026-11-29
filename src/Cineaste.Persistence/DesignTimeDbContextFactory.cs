using Cineaste.Common;

using Microsoft.EntityFrameworkCore.Design;

namespace Cineaste.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CineasteDbContext>
{
    public CineasteDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable($"ConnectionStrings__{DatabaseConstants.DatabaseResource}")
                 ?? "Host=localhost;Database=cineaste;Username=postgres;Password=design-time-only";

        var options = new DbContextOptionsBuilder<CineasteDbContext>()
            .UseNpgsql(
                connectionString,
                sql => sql.MigrationsHistoryTable(DatabaseConstants.MigrationsTableName).EnableRetryOnFailure())
            .UseSnakeCaseNamingConvention()
            .Options;

        return new CineasteDbContext(options);
    }
}
