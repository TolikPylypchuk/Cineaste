using Cineaste.Application.Kinds;
using Cineaste.Shared.Models.Series;

namespace Cineaste.Application.Series;

public class LimitedSeriesServiceTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<LimitedSeriesService> logger = XUnitLogger.Create<LimitedSeriesService>(output);

    [Fact(DisplayName = "GetLimitedSeries should return the correct limited series")]
    public async Task GetLimitedSeriesShouldReturnCorrectLimitedSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await limitedSeriesService.GetLimitedSeries(
            this.data.ListId, limitedSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(limitedSeries, actualLimitedSeries);

        Assert.Equal(limitedSeries.Id, actualLimitedSeries.Id);
        Assert.Equal(limitedSeries.Period.StartMonth, actualLimitedSeries.Period.StartMonth);
        Assert.Equal(limitedSeries.Period.StartYear, actualLimitedSeries.Period.StartYear);
        Assert.Equal(limitedSeries.Period.EndMonth, actualLimitedSeries.Period.EndMonth);
        Assert.Equal(limitedSeries.Period.EndYear, actualLimitedSeries.Period.EndYear);
        Assert.Equal(limitedSeries.Period.EpisodeCount, actualLimitedSeries.Period.EpisodeCount);
        Assert.Equal(limitedSeries.Period.IsSingleDayRelease, actualLimitedSeries.Period.IsSingleDayRelease);
        Assert.Equal(limitedSeries.WatchStatus, actualLimitedSeries.WatchStatus);
        Assert.Equal(limitedSeries.ReleaseStatus, actualLimitedSeries.ReleaseStatus);
        Assert.Equal(limitedSeries.Network, actualLimitedSeries.Network);
        Assert.Equal(limitedSeries.Kind.Id, actualLimitedSeries.Kind.Id);
        Assert.Equal(limitedSeries.ImdbId, actualLimitedSeries.ImdbId);
        Assert.Equal(limitedSeries.TmdbId, actualLimitedSeries.TmdbId);
        Assert.Equal(limitedSeries.RottenTomatoesId, actualLimitedSeries.RottenTomatoesId);
        Assert.Equal(limitedSeries.RottenTomatoesSubId, actualLimitedSeries.RottenTomatoesSubId);
    }

    [Fact(DisplayName = "GetLimitedSeries should throw if limited series isn't found")]
    public async Task GetLimitedSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var dummyId = Id.Create<LimitedSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<LimitedSeriesNotFoundException>(() =>
            limitedSeriesService.GetLimitedSeries(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.LimitedSeriesId);
    }

    [Fact(DisplayName = "AddLimitedSeries should put it into the database")]
    public async Task AddLimitedSeriesShouldPutItIntoDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var request = this.CreateLimitedSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await limitedSeriesService.AddLimitedSeries(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var limitedSeries = await dbContext.LimitedSeries.FindAsync(
            [actualLimitedSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(limitedSeries);

        this.AssertLimitedSeriesRequest(request, limitedSeries);
    }

    [Fact(DisplayName = "AddLimitedSeries should return a correct limited series")]
    public async Task AddLimitedSeriesShouldReturnCorrectLimitedSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var request = this.CreateLimitedSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await limitedSeriesService.AddLimitedSeries(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        this.AssertLimitedSeriesRequest(request, actualLimitedSeries);
    }

    [Fact(DisplayName = "AddLimitedSeries should throw if the kind is not found")]
    public async Task AddLimitedSeriesShouldThrowIfKindNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var dummyKindId = Id.Create<SeriesKind>();
        var request = this.CreateLimitedSeriesRequest() with { KindId = dummyKindId.Value };

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeriesKindNotFoundException>(() =>
            limitedSeriesService.AddLimitedSeries(
                this.data.ListId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyKindId, exception.KindId);
    }

    [Fact(DisplayName = "UpdateLimitedSeries should update it in the database")]
    public async Task UpdateLimitedSeriesShouldUpdateItInDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        var request = this.CreateLimitedSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await limitedSeriesService.UpdateLimitedSeries(
            this.data.ListId, limitedSeries.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbLimitedSeries = await dbContext.LimitedSeries.FindAsync(
            [actualLimitedSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(dbLimitedSeries);

        this.AssertLimitedSeriesRequest(request, dbLimitedSeries);
    }

    [Fact(DisplayName = "UpdateLimitedSeries should return a correct limited series")]
    public async Task UpdateLimitedSeriesShouldReturnCorrectLimitedSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        var request = this.CreateLimitedSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await limitedSeriesService.UpdateLimitedSeries(
            this.data.ListId, limitedSeries.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        this.AssertLimitedSeriesRequest(request, actualLimitedSeries);
    }

    [Fact(DisplayName = "UpdateLimitedSeries should throw if not found")]
    public async Task UpdateLimitedSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var request = this.CreateLimitedSeriesRequest();
        var dummyId = Id.Create<LimitedSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<LimitedSeriesNotFoundException>(() =>
            limitedSeriesService.UpdateLimitedSeries(
                this.data.ListId, dummyId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.LimitedSeriesId);
    }

    [Fact(DisplayName = "RemoveLimitedSeries should remote it from the database")]
    public async Task RemoveLimitedSeriesShouldRemoveItFromDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        await limitedSeriesService.RemoveLimitedSeries(
            this.data.ListId, limitedSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.LimitedSeries.All(m => m.Id != limitedSeries.Id));
    }

    [Fact(DisplayName = "RemoveLimitedSeries should throw if limited series isn't found")]
    public async Task RemoveLimitedSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var dummyId = Id.Create<LimitedSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<LimitedSeriesNotFoundException>(() =>
            limitedSeriesService.RemoveLimitedSeries(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.LimitedSeriesId);
    }

    [Fact(DisplayName = "ConvertLimitedSeriesToSeries should make the necessary database changes")]
    public async Task ConvertLimitedSeriesToSeriesShouldMakeDbChanges()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await limitedSeriesService.ConvertToRegularSeries(
            this.data.ListId, limitedSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.LimitedSeries.All(m => m.Id != limitedSeries.Id));

        var regularSeries = await dbContext.RegularSeries.FindAsync(
            [actualRegularSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(regularSeries);

        this.AssertRegularSeries(limitedSeries, regularSeries);
    }

    [Fact(DisplayName = "ConvertLimitedSeriesToSeries should return a correct regular series")]
    public async Task ConvertLimitedSeriesToSeriesShouldReturnCorrectModel()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var limitedSeriesService = this.CreateLimitedSeriesService(dbContext);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await limitedSeriesService.ConvertToRegularSeries(
            this.data.ListId, limitedSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        this.AssertRegularSeries(limitedSeries, actualRegularSeries);
    }

    private void AssertRegularSeries(LimitedSeries limitedSeries, RegularSeries regularSeries)
    {
        AssertTitles(limitedSeries.AllTitles, regularSeries.AllTitles);

        Assert.Equal(limitedSeries.WatchStatus, regularSeries.WatchStatus);
        Assert.Equal(limitedSeries.ReleaseStatus, regularSeries.ReleaseStatus);
        Assert.Equal(limitedSeries.Kind.Id, regularSeries.Kind.Id);
        Assert.Equal(limitedSeries.ImdbId, regularSeries.ImdbId);
        Assert.Equal(limitedSeries.RottenTomatoesId, regularSeries.RottenTomatoesId);

        var season = regularSeries.Seasons.First();
        var part = season.Parts.First();

        Assert.Equal(limitedSeries.Network, season.Network);
        Assert.Equal(limitedSeries.Period.StartMonth, part.Period.StartMonth);
        Assert.Equal(limitedSeries.Period.StartYear, part.Period.StartYear);
        Assert.Equal(limitedSeries.Period.EndMonth, part.Period.EndMonth);
        Assert.Equal(limitedSeries.Period.EndYear, part.Period.EndYear);
        Assert.Equal(limitedSeries.Period.EpisodeCount, part.Period.EpisodeCount);
        Assert.Equal(limitedSeries.Period.IsSingleDayRelease, part.Period.IsSingleDayRelease);
        Assert.Equal(limitedSeries.RottenTomatoesSubId, part.RottenTomatoesId);
    }

    private void AssertLimitedSeriesRequest(LimitedSeriesRequest request, LimitedSeries limitedSeries)
    {
        AssertTitles(request, limitedSeries);

        Assert.Equal(request.Period.StartMonth, limitedSeries.Period.StartMonth.Value);
        Assert.Equal(request.Period.StartYear, limitedSeries.Period.StartYear);
        Assert.Equal(request.Period.EndMonth, limitedSeries.Period.EndMonth.Value);
        Assert.Equal(request.Period.EndYear, limitedSeries.Period.EndYear);
        Assert.Equal(request.Period.EpisodeCount, limitedSeries.Period.EpisodeCount);
        Assert.Equal(request.Period.IsSingleDayRelease, limitedSeries.Period.IsSingleDayRelease);
        Assert.Equal(request.WatchStatus, limitedSeries.WatchStatus);
        Assert.Equal(request.ReleaseStatus, limitedSeries.ReleaseStatus);
        Assert.Equal(request.Network, limitedSeries.Network);
        Assert.Equal(request.KindId, limitedSeries.Kind.Id.Value);
        Assert.Equal(request.ImdbId, limitedSeries.ImdbId?.Value);
        Assert.Equal(request.TmdbId, limitedSeries.TmdbId?.Value);
        Assert.Equal(request.RottenTomatoesId, limitedSeries.RottenTomatoesId?.Value);
        Assert.Equal(request.RottenTomatoesSubId, limitedSeries.RottenTomatoesSubId?.Value);
    }

    private LimitedSeriesService CreateLimitedSeriesService(CineasteDbContext dbContext) =>
        new(
            dbContext,
            new ListProvider(dbContext),
            this.data.PosterProvider,
            this.data.ImdbRatingUpdater,
            this.data.TmdbRatingUpdater,
            this.logger);

    private LimitedSeriesRequest CreateLimitedSeriesRequest() =>
        new(
            ImmutableList.Create(new TitleRequest("Test", 1)).AsValue(),
            ImmutableList.Create(new TitleRequest("Original Test", 1)).AsValue(),
            new(Month.January.Value, 2000, Month.February.Value, 2000, 10, false),
            SeriesWatchStatus.NotWatched,
            SeriesReleaseStatus.Finished,
            "Test",
            this.data.SeriesKindId.Value,
            "tt12345678",
            123,
            "tv/series",
            "tv/series/s01",
            null);
}
