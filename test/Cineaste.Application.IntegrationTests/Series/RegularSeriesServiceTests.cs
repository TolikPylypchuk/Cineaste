using Cineaste.Application.Kinds;
using Cineaste.Shared.Models.Series;

namespace Cineaste.Application.Series;

public class RegularSeriesServiceTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<RegularSeriesService> logger = XUnitLogger.Create<RegularSeriesService>(output);

    [Fact(DisplayName = "GetRegularSeries should return the correct regular series")]
    public async Task GetRegularSeriesShouldReturnCorrectSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await regularSeriesService.GetRegularSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(regularSeries, actualRegularSeries);

        Assert.Equal(regularSeries.Id, actualRegularSeries.Id);
        Assert.Equal(regularSeries.WatchStatus, actualRegularSeries.WatchStatus);
        Assert.Equal(regularSeries.ReleaseStatus, actualRegularSeries.ReleaseStatus);
        Assert.Equal(regularSeries.Kind.Id, actualRegularSeries.Kind.Id);
        Assert.Equal(regularSeries.ImdbId, actualRegularSeries.ImdbId);
        Assert.Equal(regularSeries.TmdbId, actualRegularSeries.TmdbId);
        Assert.Equal(regularSeries.RottenTomatoesId, actualRegularSeries.RottenTomatoesId);

        foreach (var (season, actualSeason) in regularSeries.Seasons.OrderBy(s => s.SequenceNumber)
            .Zip(actualRegularSeries.Seasons.OrderBy(s => s.SequenceNumber)))
        {
            AssertTitles(season, actualSeason);

            Assert.Equal(season.SequenceNumber, actualSeason.SequenceNumber);
            Assert.Equal(season.WatchStatus, actualSeason.WatchStatus);
            Assert.Equal(season.ReleaseStatus, actualSeason.ReleaseStatus);
            Assert.Equal(season.Network, actualSeason.Network);

            foreach (var (part, actualPart) in season.Parts
                .OrderBy(p => p.Period.StartYear)
                .ThenBy(p => p.Period.StartMonth)
                .Zip(actualSeason.Parts.OrderBy(p => p.Period.StartYear).ThenBy(p => p.Period.StartMonth)))
            {
                Assert.Equal(part.Period.StartMonth, actualPart.Period.StartMonth);
                Assert.Equal(part.Period.StartYear, actualPart.Period.StartYear);
                Assert.Equal(part.Period.EndMonth, actualPart.Period.EndMonth);
                Assert.Equal(part.Period.EndYear, actualPart.Period.EndYear);
                Assert.Equal(part.Period.EpisodeCount, actualPart.Period.EpisodeCount);
                Assert.Equal(part.Period.IsSingleDayRelease, actualPart.Period.IsSingleDayRelease);
                Assert.Equal(part.RottenTomatoesId, actualPart.RottenTomatoesId);
            }
        }

        foreach (var (episode, actualEpisode) in regularSeries.SpecialEpisodes.OrderBy(e => e.SequenceNumber)
            .Zip(actualRegularSeries.SpecialEpisodes.OrderBy(e => e.SequenceNumber)))
        {
            AssertTitles(episode, actualEpisode);

            Assert.Equal(episode.SequenceNumber, actualEpisode.SequenceNumber);
            Assert.Equal(episode.IsWatched, actualEpisode.IsWatched);
            Assert.Equal(episode.IsReleased, actualEpisode.IsReleased);
            Assert.Equal(episode.Network, actualEpisode.Network);
            Assert.Equal(episode.Month, actualEpisode.Month);
            Assert.Equal(episode.Year, actualEpisode.Year);
            Assert.Equal(episode.TmdbSpecialEpisode, actualEpisode.TmdbSpecialEpisode);
            Assert.Equal(episode.RottenTomatoesId, actualEpisode.RottenTomatoesId);
        }
    }

    [Fact(DisplayName = "GetRegularSeries should throw if regular series isn't found")]
    public async Task GetRegularSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.GetRegularSeries(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "AddRegularSeries should put it into the database")]
    public async Task AddRegularSeriesShouldPutItIntoDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var request = this.CreateSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await regularSeriesService.AddRegularSeries(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var regularSeries = await dbContext.RegularSeries.FindAsync(
            [actualRegularSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(regularSeries);

        this.AssertRegularSeriesRequest(request, regularSeries);
    }

    [Fact(DisplayName = "AddRegularSeries should return a correct regular series")]
    public async Task AddRegularSeriesShouldReturnCorrectRegularSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var request = this.CreateSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await regularSeriesService.AddRegularSeries(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        this.AssertRegularSeriesRequest(request, actualRegularSeries);
    }

    [Fact(DisplayName = "AddRegularSeries should throw if the kind is not found")]
    public async Task AddRegularSeriesShouldThrowIfKindNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dummyKindId = Id.Create<SeriesKind>();
        var request = this.CreateSeriesRequest() with { KindId = dummyKindId.Value };

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeriesKindNotFoundException>(() =>
            regularSeriesService.AddRegularSeries(
                this.data.ListId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyKindId, exception.KindId);
    }

    [Fact(DisplayName = "UpdateRegularSeries should update it in the database")]
    public async Task UpdateRegularSeriesShouldUpdateItInDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);

        var request = this.CreateSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await regularSeriesService.UpdateRegularSeries(
            this.data.ListId, regularSeries.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbRegularSeries = await dbContext.RegularSeries.FindAsync(
            [actualRegularSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(dbRegularSeries);

        this.AssertRegularSeriesRequest(request, dbRegularSeries);
    }

    [Fact(DisplayName = "UpdateRegularSeries should return a correct regular series")]
    public async Task UpdateRegularSeriesShouldReturnCorrectRegularSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dbRegularSeries = await this.data.CreateRegularSeries(dbContext);

        var request = this.CreateSeriesRequest();

        dbContext.ChangeTracker.Clear();

        // Act

        var actualRegularSeries = await regularSeriesService.UpdateRegularSeries(
            this.data.ListId, dbRegularSeries.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        this.AssertRegularSeriesRequest(request, actualRegularSeries);
    }

    [Fact(DisplayName = "UpdateRegularSeries should throw if not found")]
    public async Task UpdateRegularSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dbRegularSeries = await this.data.CreateRegularSeries(dbContext);

        var request = this.CreateSeriesRequest();
        var dummyId = Id.Create<RegularSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.UpdateRegularSeries(
                this.data.ListId, dummyId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "RemoveRegularSeries should remote it from the database")]
    public async Task RemoveRegularSeriesShouldRemoveItFromDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        await regularSeriesService.RemoveRegularSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.RegularSeries.All(m => m.Id != regularSeries.Id));
    }

    [Fact(DisplayName = "RemoveRegularSeries should throw if regular series isn't found")]
    public async Task RemoveRegularSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.RemoveRegularSeries(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should make the necessary database changes")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldMakeDbChanges()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 1, numParts: 1, numSpecialEpisodes: 0);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await regularSeriesService.ConvertToLimitedSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.RegularSeries.All(m => m.Id != regularSeries.Id));

        var limitedSeries = await dbContext.LimitedSeries.FindAsync(
            [actualLimitedSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(limitedSeries);

        this.AssertLimitedSeries(regularSeries, limitedSeries);
    }

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should return a correct limited series")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldReturnCorrectLimitedSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 1, numParts: 1, numSpecialEpisodes: 0);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualLimitedSeries = await regularSeriesService.ConvertToLimitedSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        var limitedSeries = await dbContext.LimitedSeries.FindAsync(
            [actualLimitedSeries.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(limitedSeries);

        this.AssertLimitedSeries(regularSeries, limitedSeries);
    }

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should throw if regular series has multiple seasons")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldThrowIfMultipleSeasons()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 2, numParts: 1, numSpecialEpisodes: 0);

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<CannotConvertToLimitedSeriesException>(() =>
            regularSeriesService.ConvertToLimitedSeries(
                this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken));

        Assert.Equal(regularSeries.Id, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should throw " +
        "if regular series has a season with multiple parts")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldThrowIfMultipleParts()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 1, numParts: 2, numSpecialEpisodes: 0);

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<CannotConvertToLimitedSeriesException>(() =>
            regularSeriesService.ConvertToLimitedSeries(
                this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken));

        Assert.Equal(regularSeries.Id, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should throw if regular series has special episodes")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldThrowIfHasSpecialEpisodes()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 1, numParts: 1, numSpecialEpisodes: 1);

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<CannotConvertToLimitedSeriesException>(() =>
            regularSeriesService.ConvertToLimitedSeries(
                this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken));

        Assert.Equal(regularSeries.Id, exception.RegularSeriesId);
    }

    private void AssertRegularSeriesRequest(RegularSeriesRequest request, RegularSeries regularSeries)
    {
        AssertTitles(request, regularSeries);

        Assert.Equal(request.WatchStatus, regularSeries.WatchStatus);
        Assert.Equal(request.ReleaseStatus, regularSeries.ReleaseStatus);
        Assert.Equal(request.KindId, regularSeries.Kind.Id.Value);
        Assert.Equal(request.ImdbId, regularSeries.ImdbId?.Value);
        Assert.Equal(request.RottenTomatoesId, regularSeries.RottenTomatoesId?.Value);

        foreach (var (seasonRequest, season) in request.Seasons.OrderBy(s => s.SequenceNumber)
            .Zip(regularSeries.Seasons.OrderBy(s => s.SequenceNumber)))
        {
            AssertTitles(seasonRequest, season);

            Assert.Equal(seasonRequest.SequenceNumber, season.SequenceNumber);
            Assert.Equal(seasonRequest.WatchStatus, season.WatchStatus);
            Assert.Equal(seasonRequest.ReleaseStatus, season.ReleaseStatus);
            Assert.Equal(seasonRequest.Network, season.Network);

            foreach (var (partRequest, part) in seasonRequest.Parts
                .OrderBy(p => p.Period.StartYear)
                .ThenBy(p => p.Period.StartMonth)
                .Zip(season.Parts.OrderBy(p => p.Period.StartYear).ThenBy(p => p.Period.StartMonth)))
            {
                Assert.Equal(partRequest.Period.StartMonth, part.Period.StartMonth.Value);
                Assert.Equal(partRequest.Period.StartYear, part.Period.StartYear);
                Assert.Equal(partRequest.Period.EndMonth, part.Period.EndMonth.Value);
                Assert.Equal(partRequest.Period.EndYear, part.Period.EndYear);
                Assert.Equal(partRequest.Period.EpisodeCount, part.Period.EpisodeCount);
                Assert.Equal(partRequest.Period.IsSingleDayRelease, part.Period.IsSingleDayRelease);
                Assert.Equal(partRequest.RottenTomatoesId, part.RottenTomatoesId?.Value);
            }
        }

        foreach (var (episodeRequest, episode) in request.SpecialEpisodes.OrderBy(e => e.SequenceNumber)
            .Zip(regularSeries.SpecialEpisodes.OrderBy(e => e.SequenceNumber)))
        {
            AssertTitles(episodeRequest, episode);

            Assert.Equal(episodeRequest.SequenceNumber, episode.SequenceNumber);
            Assert.Equal(episodeRequest.IsWatched, episode.IsWatched);
            Assert.Equal(episodeRequest.IsReleased, episode.IsReleased);
            Assert.Equal(episodeRequest.Network, episode.Network);
            Assert.Equal(episodeRequest.Month, episode.Month.Value);
            Assert.Equal(episodeRequest.Year, episode.Year);
            Assert.Equal(episodeRequest.RottenTomatoesId, episode.RottenTomatoesId?.Value);
        }
    }

    private void AssertLimitedSeries(RegularSeries regularSeries, LimitedSeries limitedSeries)
    {
        AssertTitles(regularSeries.AllTitles, limitedSeries.AllTitles);

        Assert.Equal(regularSeries.WatchStatus, limitedSeries.WatchStatus);
        Assert.Equal(regularSeries.ReleaseStatus, limitedSeries.ReleaseStatus);
        Assert.Equal(regularSeries.Kind.Id, limitedSeries.Kind.Id);
        Assert.Equal(regularSeries.ImdbId, limitedSeries.ImdbId);
        Assert.Equal(regularSeries.RottenTomatoesId, limitedSeries.RottenTomatoesId);

        var season = regularSeries.Seasons.First();
        var part = season.Parts.First();

        Assert.Equal(season.Network, limitedSeries.Network);
        Assert.Equal(part.Period.StartMonth, limitedSeries.Period.StartMonth);
        Assert.Equal(part.Period.StartYear, limitedSeries.Period.StartYear);
        Assert.Equal(part.Period.EndMonth, limitedSeries.Period.EndMonth);
        Assert.Equal(part.Period.EndYear, limitedSeries.Period.EndYear);
        Assert.Equal(part.Period.EpisodeCount, limitedSeries.Period.EpisodeCount);
        Assert.Equal(part.Period.IsSingleDayRelease, limitedSeries.Period.IsSingleDayRelease);
        Assert.Equal(part.RottenTomatoesId, limitedSeries.RottenTomatoesSubId);
    }

    private RegularSeriesService CreateSeriesService(CineasteDbContext dbContext) =>
        new(
            dbContext,
            new ListProvider(dbContext),
            this.data.PosterProvider,
            this.data.ImdbRatingUpdater,
            this.data.TmdbRatingUpdater,
            this.logger);

    private RegularSeriesRequest CreateSeriesRequest() =>
        new(
            ImmutableList.Create(new TitleRequest("Test", 1)).AsValue(),
            ImmutableList.Create(new TitleRequest("Original Test", 1)).AsValue(),
            SeriesWatchStatus.NotWatched,
            SeriesReleaseStatus.Finished,
            this.data.SeriesKindId.Value,
            ImmutableList.Create(this.CreateSeasonRequest(1), this.CreateSeasonRequest(2)).AsValue(),
            ImmutableList.Create(this.CreateSpecialEpisodeRequest(3)).AsValue(),
            "tt12345678",
            123,
            "tv/series",
            null);

    private SeasonRequest CreateSeasonRequest(int num) =>
        new(
            null,
            ImmutableList.Create(new TitleRequest($"Season {num}", 1)).AsValue(),
            ImmutableList.Create(new TitleRequest($"Season {num}", 1)).AsValue(),
            num,
            SeasonWatchStatus.NotWatched,
            SeasonReleaseStatus.Finished,
            "Test",
            ImmutableList.Create(new SeasonPartRequest(
                null, new(1, 2000 + num, 2, 2000 + num, 10, false), "tv/series/s01")).AsValue());

    private SpecialEpisodeRequest CreateSpecialEpisodeRequest(int num) =>
        new(
            null,
            ImmutableList.Create(new TitleRequest("Test", 1)).AsValue(),
            ImmutableList.Create(new TitleRequest("Original Test", 1)).AsValue(),
            num,
            false,
            true,
            "Test",
            1,
            2000 + num,
            0,
            1,
            "tv/series/episode");
}
