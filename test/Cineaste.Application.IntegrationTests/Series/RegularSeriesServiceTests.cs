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

        // Act

        var model = await regularSeriesService.GetRegularSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(regularSeries, model);

        Assert.Equal(regularSeries.Id.Value, model.Id);
        Assert.Equal(regularSeries.WatchStatus, model.WatchStatus);
        Assert.Equal(regularSeries.ReleaseStatus, model.ReleaseStatus);
        Assert.Equal(regularSeries.Kind.Id.Value, model.Kind.Id);
        Assert.Equal(regularSeries.ImdbId?.Value, model.ImdbId);
        Assert.Equal(regularSeries.RottenTomatoesId?.Value, model.RottenTomatoesId);

        foreach (var (season, seasonModel) in regularSeries.Seasons.OrderBy(s => s.SequenceNumber)
            .Zip(model.Seasons.OrderBy(s => s.SequenceNumber)))
        {
            AssertTitles(season, seasonModel);

            Assert.Equal(season.SequenceNumber, seasonModel.SequenceNumber);
            Assert.Equal(season.WatchStatus, seasonModel.WatchStatus);
            Assert.Equal(season.ReleaseStatus, seasonModel.ReleaseStatus);
            Assert.Equal(season.Network, seasonModel.Network);

            foreach (var (part, partModel) in season.Parts
                .OrderBy(p => p.Period.StartYear)
                .ThenBy(p => p.Period.StartMonth)
                .Zip(seasonModel.Parts.OrderBy(p => p.Period.StartYear).ThenBy(p => p.Period.StartMonth)))
            {
                Assert.Equal(part.Period.StartMonth.Value, partModel.Period.StartMonth);
                Assert.Equal(part.Period.StartYear, partModel.Period.StartYear);
                Assert.Equal(part.Period.EndMonth.Value, partModel.Period.EndMonth);
                Assert.Equal(part.Period.EndYear, partModel.Period.EndYear);
                Assert.Equal(part.Period.EpisodeCount, partModel.Period.EpisodeCount);
                Assert.Equal(part.Period.IsSingleDayRelease, partModel.Period.IsSingleDayRelease);
                Assert.Equal(part.RottenTomatoesId?.Value, partModel.RottenTomatoesId);
            }
        }

        foreach (var (episode, episodeModel) in regularSeries.SpecialEpisodes.OrderBy(e => e.SequenceNumber)
            .Zip(model.SpecialEpisodes.OrderBy(e => e.SequenceNumber)))
        {
            AssertTitles(episode, episodeModel);

            Assert.Equal(episode.SequenceNumber, episodeModel.SequenceNumber);
            Assert.Equal(episode.IsWatched, episodeModel.IsWatched);
            Assert.Equal(episode.IsReleased, episodeModel.IsReleased);
            Assert.Equal(episode.Network, episodeModel.Network);
            Assert.Equal(episode.Month.Value, episodeModel.Month);
            Assert.Equal(episode.Year, episodeModel.Year);
            Assert.Equal(episode.RottenTomatoesId?.Value, episodeModel.RottenTomatoesId);
        }
    }

    [Fact(DisplayName = "GetRegularSeries should throw if regular series isn't found")]
    public async Task GetRegularSeriesShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();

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

        // Act

        var model = await regularSeriesService.AddRegularSeries(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var regularSeries = await dbContext.RegularSeries.FindAsync(
            [Id.For<RegularSeries>(model.Id)], TestContext.Current.CancellationToken);

        Assert.NotNull(regularSeries);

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

    [Fact(DisplayName = "AddRegularSeries should return a correct model")]
    public async Task AddRegularSeriesShouldReturnCorrectModel()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var request = this.CreateSeriesRequest();

        // Act

        var model = await regularSeriesService.AddRegularSeries(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(request, model);

        Assert.Equal(request.WatchStatus, model.WatchStatus);
        Assert.Equal(request.ReleaseStatus, model.ReleaseStatus);
        Assert.Equal(request.KindId, model.Kind.Id);
        Assert.Equal(request.ImdbId, model.ImdbId);
        Assert.Equal(request.RottenTomatoesId, model.RottenTomatoesId);

        foreach (var (seasonRequest, seasonModel) in request.Seasons.OrderBy(s => s.SequenceNumber)
            .Zip(model.Seasons.OrderBy(s => s.SequenceNumber)))
        {
            AssertTitles(seasonRequest, seasonModel);

            Assert.Equal(seasonRequest.SequenceNumber, seasonModel.SequenceNumber);
            Assert.Equal(seasonRequest.WatchStatus, seasonModel.WatchStatus);
            Assert.Equal(seasonRequest.ReleaseStatus, seasonModel.ReleaseStatus);
            Assert.Equal(seasonRequest.Network, seasonModel.Network);

            foreach (var (partRequest, partModel) in seasonRequest.Parts
                .OrderBy(p => p.Period.StartYear)
                .ThenBy(p => p.Period.StartMonth)
                .Zip(seasonModel.Parts.OrderBy(p => p.Period.StartYear).ThenBy(p => p.Period.StartMonth)))
            {
                Assert.Equal(partRequest.Period.StartMonth, partModel.Period.StartMonth);
                Assert.Equal(partRequest.Period.StartYear, partModel.Period.StartYear);
                Assert.Equal(partRequest.Period.EndMonth, partModel.Period.EndMonth);
                Assert.Equal(partRequest.Period.EndYear, partModel.Period.EndYear);
                Assert.Equal(partRequest.Period.EpisodeCount, partModel.Period.EpisodeCount);
                Assert.Equal(partRequest.Period.IsSingleDayRelease, partModel.Period.IsSingleDayRelease);
                Assert.Equal(partRequest.RottenTomatoesId, partModel.RottenTomatoesId);
            }
        }

        foreach (var (episodeRequest, episodeModel) in request.SpecialEpisodes.OrderBy(e => e.SequenceNumber)
            .Zip(model.SpecialEpisodes.OrderBy(e => e.SequenceNumber)))
        {
            AssertTitles(episodeRequest, episodeModel);

            Assert.Equal(episodeRequest.SequenceNumber, episodeModel.SequenceNumber);
            Assert.Equal(episodeRequest.IsWatched, episodeModel.IsWatched);
            Assert.Equal(episodeRequest.IsReleased, episodeModel.IsReleased);
            Assert.Equal(episodeRequest.Network, episodeModel.Network);
            Assert.Equal(episodeRequest.Month, episodeModel.Month);
            Assert.Equal(episodeRequest.Year, episodeModel.Year);
            Assert.Equal(episodeRequest.RottenTomatoesId, episodeModel.RottenTomatoesId);
        }
    }

    [Fact(DisplayName = "AddRegularSeries should throw if the kind is not found")]
    public async Task AddRegularSeriesShouldThrowIfKindNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dummyKindId = Id.Create<SeriesKind>();
        var request = this.CreateSeriesRequest() with { KindId = dummyKindId.Value };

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

        // Act

        var model = await regularSeriesService.UpdateRegularSeries(
            this.data.ListId, regularSeries.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbRegularSeries = await dbContext.RegularSeries.FindAsync(
            [Id.For<RegularSeries>(model.Id)], TestContext.Current.CancellationToken);

        Assert.NotNull(dbRegularSeries);

        AssertTitles(request, dbRegularSeries);

        Assert.Equal(request.WatchStatus, dbRegularSeries.WatchStatus);
        Assert.Equal(request.ReleaseStatus, dbRegularSeries.ReleaseStatus);
        Assert.Equal(request.KindId, dbRegularSeries.Kind.Id.Value);
        Assert.Equal(request.ImdbId, dbRegularSeries.ImdbId?.Value);
        Assert.Equal(request.RottenTomatoesId, dbRegularSeries.RottenTomatoesId?.Value);

        foreach (var (seasonRequest, season) in request.Seasons.OrderBy(s => s.SequenceNumber)
            .Zip(dbRegularSeries.Seasons.OrderBy(s => s.SequenceNumber)))
        {
            AssertTitles(seasonRequest, season);

            Assert.Equal(seasonRequest.SequenceNumber, season.SequenceNumber);
            Assert.Equal(seasonRequest.WatchStatus, season.WatchStatus);
            Assert.Equal(seasonRequest.ReleaseStatus, season.ReleaseStatus);
            Assert.Equal(seasonRequest.Network, season.Network);

            foreach (var (periodRequest, period) in seasonRequest.Parts
                .OrderBy(p => p.Period.StartYear)
                .ThenBy(p => p.Period.StartMonth)
                .Zip(season.Parts.OrderBy(p => p.Period.StartYear).ThenBy(p => p.Period.StartMonth)))
            {
                Assert.Equal(periodRequest.Period.StartMonth, period.Period.StartMonth.Value);
                Assert.Equal(periodRequest.Period.StartYear, period.Period.StartYear);
                Assert.Equal(periodRequest.Period.EndMonth, period.Period.EndMonth.Value);
                Assert.Equal(periodRequest.Period.EndYear, period.Period.EndYear);
                Assert.Equal(periodRequest.Period.EpisodeCount, period.Period.EpisodeCount);
                Assert.Equal(periodRequest.Period.IsSingleDayRelease, period.Period.IsSingleDayRelease);
                Assert.Equal(periodRequest.RottenTomatoesId, period.RottenTomatoesId?.Value);
            }
        }

        foreach (var (episodeRequest, episode) in request.SpecialEpisodes.OrderBy(e => e.SequenceNumber)
            .Zip(dbRegularSeries.SpecialEpisodes.OrderBy(e => e.SequenceNumber)))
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

    [Fact(DisplayName = "UpdateRegularSeries should return a correct model")]
    public async Task UpdateRegularSeriesShouldReturnCorrectModel()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var dbRegularSeries = await this.data.CreateRegularSeries(dbContext);

        var request = this.CreateSeriesRequest();

        // Act

        var model = await regularSeriesService.UpdateRegularSeries(
            this.data.ListId, dbRegularSeries.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(request, model);

        Assert.Equal(request.WatchStatus, model.WatchStatus);
        Assert.Equal(request.ReleaseStatus, model.ReleaseStatus);
        Assert.Equal(request.KindId, model.Kind.Id);
        Assert.Equal(request.ImdbId, model.ImdbId);
        Assert.Equal(request.RottenTomatoesId, model.RottenTomatoesId);

        foreach (var (seasonRequest, seasonModel) in request.Seasons.OrderBy(s => s.SequenceNumber)
            .Zip(model.Seasons.OrderBy(s => s.SequenceNumber)))
        {
            AssertTitles(seasonRequest, seasonModel);

            Assert.Equal(seasonRequest.SequenceNumber, seasonModel.SequenceNumber);
            Assert.Equal(seasonRequest.WatchStatus, seasonModel.WatchStatus);
            Assert.Equal(seasonRequest.ReleaseStatus, seasonModel.ReleaseStatus);
            Assert.Equal(seasonRequest.Network, seasonModel.Network);

            foreach (var (partRequest, partModel) in seasonRequest.Parts
                .OrderBy(p => p.Period.StartYear)
                .ThenBy(p => p.Period.StartMonth)
                .Zip(seasonModel.Parts.OrderBy(p => p.Period.StartYear).ThenBy(p => p.Period.StartMonth)))
            {
                Assert.Equal(partRequest.Period.StartMonth, partModel.Period.StartMonth);
                Assert.Equal(partRequest.Period.StartYear, partModel.Period.StartYear);
                Assert.Equal(partRequest.Period.EndMonth, partModel.Period.EndMonth);
                Assert.Equal(partRequest.Period.EndYear, partModel.Period.EndYear);
                Assert.Equal(partRequest.Period.EpisodeCount, partModel.Period.EpisodeCount);
                Assert.Equal(partRequest.Period.IsSingleDayRelease, partModel.Period.IsSingleDayRelease);
                Assert.Equal(partRequest.RottenTomatoesId, partModel.RottenTomatoesId);
            }
        }

        foreach (var (episodeRequest, episodeModel) in request.SpecialEpisodes.OrderBy(e => e.SequenceNumber)
            .Zip(model.SpecialEpisodes.OrderBy(e => e.SequenceNumber)))
        {
            AssertTitles(episodeRequest, episodeModel);

            Assert.Equal(episodeRequest.SequenceNumber, episodeModel.SequenceNumber);
            Assert.Equal(episodeRequest.IsWatched, episodeModel.IsWatched);
            Assert.Equal(episodeRequest.IsReleased, episodeModel.IsReleased);
            Assert.Equal(episodeRequest.Network, episodeModel.Network);
            Assert.Equal(episodeRequest.Month, episodeModel.Month);
            Assert.Equal(episodeRequest.Year, episodeModel.Year);
            Assert.Equal(episodeRequest.RottenTomatoesId, episodeModel.RottenTomatoesId);
        }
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

        // Act

        var model = await regularSeriesService.ConvertToLimitedSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.RegularSeries.All(m => m.Id != regularSeries.Id));

        var limitedSeries = await dbContext.LimitedSeries.FindAsync(
            [Id.For<LimitedSeries>(model.Id)], TestContext.Current.CancellationToken);

        Assert.NotNull(limitedSeries);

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

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should return a correct model")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldReturnCorrectModel()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 1, numParts: 1, numSpecialEpisodes: 0);

        // Act

        var model = await regularSeriesService.ConvertToLimitedSeries(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        var limitedSeries = await dbContext.LimitedSeries.FindAsync(
            [Id.For<LimitedSeries>(model.Id)], TestContext.Current.CancellationToken);

        Assert.NotNull(limitedSeries);

        AssertTitles(limitedSeries, model);

        Assert.Equal(limitedSeries.Id.Value, model.Id);
        Assert.Equal(limitedSeries.Period.StartMonth.Value, model.Period.StartMonth);
        Assert.Equal(limitedSeries.Period.StartYear, model.Period.StartYear);
        Assert.Equal(limitedSeries.Period.EndMonth.Value, model.Period.EndMonth);
        Assert.Equal(limitedSeries.Period.EndYear, model.Period.EndYear);
        Assert.Equal(limitedSeries.Period.EpisodeCount, model.Period.EpisodeCount);
        Assert.Equal(limitedSeries.Period.IsSingleDayRelease, model.Period.IsSingleDayRelease);
        Assert.Equal(limitedSeries.WatchStatus, model.WatchStatus);
        Assert.Equal(limitedSeries.ReleaseStatus, model.ReleaseStatus);
        Assert.Equal(limitedSeries.Network, model.Network);
        Assert.Equal(limitedSeries.Kind.Id.Value, model.Kind.Id);
        Assert.Equal(limitedSeries.ImdbId?.Value, model.ImdbId);
        Assert.Equal(limitedSeries.RottenTomatoesId?.Value, model.RottenTomatoesId);
        Assert.Equal(limitedSeries.RottenTomatoesSubId?.Value, model.RottenTomatoesSubId);
    }

    [Fact(DisplayName = "ConvertRegularSeriesToLimitedSeries should throw if regular series has multiple seasons")]
    public async Task ConvertRegularSeriesToLimitedSeriesShouldThrowIfMultipleSeasons()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(
            dbContext, numSeasons: 2, numParts: 1, numSpecialEpisodes: 0);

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

        // Act + Assert

        var exception = await Assert.ThrowsAsync<CannotConvertToLimitedSeriesException>(() =>
            regularSeriesService.ConvertToLimitedSeries(
                this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken));

        Assert.Equal(regularSeries.Id, exception.RegularSeriesId);
    }

    private RegularSeriesService CreateSeriesService(CineasteDbContext dbContext) =>
        new(
            dbContext,
            new ListProvider(dbContext),
            this.data.PosterProvider,
            this.data.PosterUrlProvider,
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
            null,
            null,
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
                null, new(1, 2000 + num, 2, 2000 + num, 10, false), null)).AsValue());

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
            null,
            null,
            null);
}
