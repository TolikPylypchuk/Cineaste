using Microsoft.EntityFrameworkCore;

using Testcontainers.PostgreSql;
using Testcontainers.Xunit;

using Xunit.Sdk;

[assembly: AssemblyFixture(typeof(DbFixture))]

namespace Cineaste.Application.Testing.Fixture;

public sealed class DbFixture(IMessageSink messageSink)
    : ContainerFixture<PostgreSqlBuilder, PostgreSqlContainer>(messageSink)
{
    public DataFixture CreateDataFixture() =>
        new(this);

    public CineasteDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CineasteDbContext>()
            .UseNpgsql(
                this.Container.GetConnectionString(),
                sql => sql.MigrationsHistoryTable(DatabaseConstants.MigrationsTableName).EnableRetryOnFailure())
            .UseSnakeCaseNamingConvention()
            .Options;

        return new CineasteDbContext(options);
    }

    protected override PostgreSqlBuilder Configure() =>
        new PostgreSqlBuilder("postgres:19")
            .WithReuse(true)
            .WithLabel("reuse-id", "DB");

    protected override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        var dbContext = this.CreateDbContext();
        await dbContext.Database.MigrateAsync(TestContext.Current.CancellationToken);

        dbContext.Tags.RemoveRange(dbContext.Tags);
        dbContext.FranchiseItems.RemoveRange(dbContext.FranchiseItems);
        dbContext.Franchises.RemoveRange(dbContext.Franchises);
        dbContext.Movies.RemoveRange(dbContext.Movies);
        dbContext.SeasonParts.RemoveRange(dbContext.SeasonParts);
        dbContext.Seasons.RemoveRange(dbContext.Seasons);
        dbContext.SpecialEpisodes.RemoveRange(dbContext.SpecialEpisodes);
        dbContext.RegularSeries.RemoveRange(dbContext.RegularSeries);
        dbContext.LimitedSeries.RemoveRange(dbContext.LimitedSeries);
        dbContext.MovieKinds.RemoveRange(dbContext.MovieKinds);
        dbContext.SeriesKinds.RemoveRange(dbContext.SeriesKinds);
        dbContext.ListConfigurations.RemoveRange(dbContext.ListConfigurations);
        dbContext.ListItems.RemoveRange(dbContext.ListItems);
        dbContext.Lists.RemoveRange(dbContext.Lists);
        dbContext.SavedImdbRatings.RemoveRange(dbContext.SavedImdbRatings);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
