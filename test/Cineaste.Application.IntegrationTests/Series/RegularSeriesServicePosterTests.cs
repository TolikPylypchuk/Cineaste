using System.Security.Cryptography;

namespace Cineaste.Application.Series;

public sealed class RegularSeriesServicePosterTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<RegularSeriesService> logger = XUnitLogger.Create<RegularSeriesService>(output);

    [Fact(DisplayName = "GetRegularSeriesPoster should get the series poster")]
    public async Task GetRegularSeriesPoster()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var poster = await this.data.CreateRegularSeriesPoster(regularSeries, dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualPoster = await regularSeriesService.GetRegularSeriesPoster(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(poster.Data, actualPoster.Data);
        Assert.Equal(poster.ContentType, actualPoster.ContentType);
    }

    [Fact(DisplayName = "GetRegularSeriesPoster should throw if series isn't found")]
    public async Task GetRegularSeriesPosterSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.GetRegularSeriesPoster(
                this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "GetRegularSeriesPoster should throw if poster isn't found")]
    public async Task GetRegularSeriesPosterNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesPosterNotFoundException>(() =>
            regularSeriesService.GetRegularSeriesPoster(
                this.data.ListId, series.Id, TestContext.Current.CancellationToken));

        Assert.Equal(series.Id, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "GetSeasonPoster should get the season poster")]
    public async Task GetSeasonPoster()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var part = series.Seasons.First().Parts.First();
        var poster = await this.data.CreateSeasonPoster(part, dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualPoster = await regularSeriesService.GetSeasonPoster(
            this.data.ListId, series.Id, part.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(poster.Data, actualPoster.Data);
        Assert.Equal(poster.ContentType, actualPoster.ContentType);
    }

    [Fact(DisplayName = "GetSeasonPoster should throw if series isn't found")]
    public async Task GetSeasonPosterSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyPartId = Id.Create<SeasonPart>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.GetSeasonPoster(
                this.data.ListId, dummyRegularSeriesId, dummyPartId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "GetSeasonPoster should throw if season part isn't found")]
    public async Task GetSeasonPosterSeasonPartNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var dummyId = Id.Create<SeasonPart>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeasonPartNotFoundException>(() =>
            regularSeriesService.GetSeasonPoster(
                this.data.ListId, series.Id, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.PartId);
    }

    [Fact(DisplayName = "GetSeasonPoster should throw if poster isn't found")]
    public async Task GetSeasonPosterNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var part = series.Seasons.First().Parts.First();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeasonPosterNotFoundException>(() =>
            regularSeriesService.GetSeasonPoster(
                this.data.ListId, series.Id, part.Id, TestContext.Current.CancellationToken));

        Assert.Equal(part.Id, exception.PartId);
    }

    [Fact(DisplayName = "GetSpecialEpisodePoster should get the special episode poster")]
    public async Task GetSpecialEpisodePoster()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var episode = regularSeries.SpecialEpisodes.First();
        var poster = await this.data.CreateSpecialEpisodePoster(episode, dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualPoster = await regularSeriesService.GetSpecialEpisodePoster(
            this.data.ListId, regularSeries.Id, episode.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(poster.Data, actualPoster.Data);
        Assert.Equal(poster.ContentType, actualPoster.ContentType);
    }

    [Fact(DisplayName = "GetSpecialEpisodePoster should throw if series isn't found")]
    public async Task GetSpecialEpisodePosterSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyEpisodeId = Id.Create<SpecialEpisode>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.GetSpecialEpisodePoster(
                this.data.ListId, dummyRegularSeriesId, dummyEpisodeId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "GetSpecialEpisodePoster should throw if episode isn't found")]
    public async Task GetSpecialEpisodePosterEpisodeNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var dummyId = Id.Create<SpecialEpisode>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SpecialEpisodeNotFoundException>(() =>
            regularSeriesService.GetSpecialEpisodePoster(
                this.data.ListId, series.Id, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.EpisodeId);
    }

    [Fact(DisplayName = "GetSpecialEpisodePoster should throw if poster isn't found")]
    public async Task GetSpecialEpisodePosterNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var episode = series.SpecialEpisodes.First();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SpecialEpisodePosterNotFoundException>(() =>
            regularSeriesService.GetSpecialEpisodePoster(
                this.data.ListId, series.Id, episode.Id, TestContext.Current.CancellationToken));

        Assert.Equal(episode.Id, exception.EpisodeId);
    }

    [Fact(DisplayName = "SetRegularSeriesPoster should set the series poster from a stream")]
    public async Task SetRegularSeriesPosterStream()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var poster = await this.data.CreateRegularSeriesPoster(regularSeries, dbContext);

        var posterData = this.data.CreatePosterContent();
        var posterContent = await posterData.ReadDataAsync(TestContext.Current.CancellationToken);

        dbContext.ChangeTracker.Clear();

        // Act

        var posterHash = await regularSeriesService.SetRegularSeriesPoster(
            this.data.ListId, regularSeries.Id, posterData, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(SHA256.HashData(posterContent.Data), Convert.FromHexString(posterHash.Value));

        Assert.False(dbContext.RegularSeriesPosters.Any(p => p.Id == poster.Id));

        var dbPoster = dbContext.RegularSeriesPosters.FirstOrDefault(p => p.RegularSeries == regularSeries);

        Assert.NotNull(dbPoster);
        Assert.Equal(posterContent.Data, dbPoster.Data);
        Assert.Equal(posterContent.Type, dbPoster.ContentType);
    }

    [Fact(DisplayName = "SetRegularSeriesPoster from stream should throw if the series isn't found")]
    public async Task SetRegularSeriesPosterStreamSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();
        var posterData = this.data.CreatePosterContent();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.SetRegularSeriesPoster(
                this.data.ListId, dummyId, posterData, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "SetRegularSeriesPoster should set the series poster from a URL")]
    public async Task SetRegularSeriesPosterUrl()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var poster = await this.data.CreateRegularSeriesPoster(series, dbContext);

        var posterData = this.data.CreatePosterContent();
        var posterContent = await posterData.ReadDataAsync(TestContext.Current.CancellationToken);

        var request = this.data.CreatePosterUrlRequest();

        this.data.PosterProvider
            .FetchPoster(request, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult(posterData));

        dbContext.ChangeTracker.Clear();

        // Act

        var posterHash = await regularSeriesService.SetRegularSeriesPoster(
            this.data.ListId, series.Id, request, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(SHA256.HashData(posterContent.Data), Convert.FromHexString(posterHash.Value));

        Assert.False(dbContext.RegularSeriesPosters.Any(p => p.Id == poster.Id));

        var dbPoster = dbContext.RegularSeriesPosters.FirstOrDefault(p => p.RegularSeries == series);

        Assert.NotNull(dbPoster);
        Assert.Equal(posterContent.Data, dbPoster.Data);
        Assert.Equal(posterContent.Type, dbPoster.ContentType);
    }

    [Fact(DisplayName = "SetRegularSeriesPoster from a URL should throw if the series isn't found")]
    public async Task SetRegularSeriesPosterUrlSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();
        var posterData = this.data.CreatePosterContent();

        var request = this.data.CreatePosterUrlRequest();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.SetRegularSeriesPoster(
                this.data.ListId, dummyId, request, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);

        await this.data.PosterProvider
            .DidNotReceive()
            .FetchPoster(request, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "SetSeasonPoster should set the season poster from a stream")]
    public async Task SetSeasonPosterStream()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var part = series.Seasons.First().Parts.First();
        var poster = await this.data.CreateSeasonPoster(part, dbContext);

        var posterData = this.data.CreatePosterContent();
        var posterContent = await posterData.ReadDataAsync(TestContext.Current.CancellationToken);

        dbContext.ChangeTracker.Clear();

        // Act

        var posterHash = await regularSeriesService.SetSeasonPoster(
            this.data.ListId, series.Id, part.Id, posterData, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(SHA256.HashData(posterContent.Data), Convert.FromHexString(posterHash.Value));

        Assert.False(dbContext.SeasonPosters.Any(p => p.Id == poster.Id));

        var dbPoster = dbContext.SeasonPosters.FirstOrDefault(p => p.SeasonPart == part);

        Assert.NotNull(dbPoster);
        Assert.Equal(posterContent.Data, dbPoster.Data);
        Assert.Equal(posterContent.Type, dbPoster.ContentType);
    }

    [Fact(DisplayName = "SetSeasonPoster from stream should throw if the series isn't found")]
    public async Task SetSeasonPosterStreamSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyPartId = Id.Create<SeasonPart>();
        var posterData = this.data.CreatePosterContent();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.SetSeasonPoster(
                this.data.ListId,
                dummyRegularSeriesId,
                dummyPartId,
                posterData,
                TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "SetSeasonPoster from stream should throw if the season part isn't found")]
    public async Task SetSeasonPosterStreamSeasonPartNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var dummyPartId = Id.Create<SeasonPart>();
        var posterData = this.data.CreatePosterContent();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeasonPartNotFoundException>(() =>
            regularSeriesService.SetSeasonPoster(
                this.data.ListId, series.Id, dummyPartId, posterData, TestContext.Current.CancellationToken));

        Assert.Equal(dummyPartId, exception.PartId);
    }

    [Fact(DisplayName = "SetSeasonPoster should set the season poster from a URL")]
    public async Task SetSeasonPosterUrl()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var part = series.Seasons.First().Parts.First();
        var poster = await this.data.CreateSeasonPoster(part, dbContext);

        var posterData = this.data.CreatePosterContent();
        var posterContent = await posterData.ReadDataAsync(TestContext.Current.CancellationToken);

        var request = this.data.CreatePosterUrlRequest();

        this.data.PosterProvider
            .FetchPoster(request, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult(posterData));

        dbContext.ChangeTracker.Clear();

        // Act

        var posterHash = await regularSeriesService.SetSeasonPoster(
            this.data.ListId, series.Id, part.Id, request, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(SHA256.HashData(posterContent.Data), Convert.FromHexString(posterHash.Value));

        Assert.False(dbContext.SeasonPosters.Any(p => p.Id == poster.Id));

        var dbPoster = dbContext.SeasonPosters.FirstOrDefault(p => p.SeasonPart == part);

        Assert.NotNull(dbPoster);
        Assert.Equal(posterContent.Data, dbPoster.Data);
        Assert.Equal(posterContent.Type, dbPoster.ContentType);
    }

    [Fact(DisplayName = "SetSeasonPoster from a URL should throw if the series isn't found")]
    public async Task SetSeasonPosterUrlSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyPartId = Id.Create<SeasonPart>();
        var posterData = this.data.CreatePosterContent();

        var request = this.data.CreatePosterUrlRequest();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.SetSeasonPoster(
                this.data.ListId, dummyRegularSeriesId, dummyPartId, request, TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);

        await this.data.PosterProvider
            .DidNotReceive()
            .FetchPoster(request, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "SetSeasonPoster from a URL should throw if the season part isn't found")]
    public async Task SetSeasonPosterUrlSeasonPartNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var dummyPartId = Id.Create<SeasonPart>();
        var posterData = this.data.CreatePosterContent();

        var request = this.data.CreatePosterUrlRequest();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeasonPartNotFoundException>(() =>
            regularSeriesService.SetSeasonPoster(
                this.data.ListId, series.Id, dummyPartId, request, TestContext.Current.CancellationToken));

        Assert.Equal(dummyPartId, exception.PartId);

        await this.data.PosterProvider
            .DidNotReceive()
            .FetchPoster(request, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "SetSpecialEpisodePoster should set the special episode poster from a stream")]
    public async Task SetSpecialEpisodePosterStream()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);
        var episode = series.SpecialEpisodes.First();
        var poster = await this.data.CreateSpecialEpisodePoster(episode, dbContext);

        var posterData = this.data.CreatePosterContent();
        var posterContent = await posterData.ReadDataAsync(TestContext.Current.CancellationToken);

        dbContext.ChangeTracker.Clear();

        // Act

        var posterHash = await regularSeriesService.SetSpecialEpisodePoster(
            this.data.ListId, series.Id, episode.Id, posterData, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(SHA256.HashData(posterContent.Data), Convert.FromHexString(posterHash.Value));

        Assert.False(dbContext.SpecialEpisodePosters.Any(p => p.Id == poster.Id));

        var dbPoster = dbContext.SpecialEpisodePosters.FirstOrDefault(p => p.SpecialEpisode == episode);

        Assert.NotNull(dbPoster);
        Assert.Equal(posterContent.Data, dbPoster.Data);
        Assert.Equal(posterContent.Type, dbPoster.ContentType);
    }

    [Fact(DisplayName = "SetSpecialEpisodePoster from stream should throw if the series isn't found")]
    public async Task SetSpecialEpisodePosterStreamSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyEpisodeId = Id.Create<SpecialEpisode>();
        var posterData = this.data.CreatePosterContent();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.SetSpecialEpisodePoster(
                this.data.ListId,
                dummyRegularSeriesId,
                dummyEpisodeId,
                posterData,
                TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "SetSpecialEpisodePoster from stream should throw if the special episode isn't found")]
    public async Task SetSpecialEpisodePosterStreamEpisodeNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var dummyEpisodeId = Id.Create<SpecialEpisode>();
        var posterData = this.data.CreatePosterContent();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SpecialEpisodeNotFoundException>(() =>
            regularSeriesService.SetSpecialEpisodePoster(
                this.data.ListId, regularSeries.Id, dummyEpisodeId, posterData, TestContext.Current.CancellationToken));

        Assert.Equal(dummyEpisodeId, exception.EpisodeId);
    }

    [Fact(DisplayName = "SetSpecialEpisodePoster should set the special episode poster from a URL")]
    public async Task SetSpecialEpisodePosterUrl()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var episode = regularSeries.SpecialEpisodes.First();
        var poster = await this.data.CreateSpecialEpisodePoster(episode, dbContext);

        var posterData = this.data.CreatePosterContent();
        var posterContent = await posterData.ReadDataAsync(TestContext.Current.CancellationToken);

        var request = this.data.CreatePosterUrlRequest();

        this.data.PosterProvider
            .FetchPoster(request, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult(posterData));

        dbContext.ChangeTracker.Clear();

        // Act

        var posterHash = await regularSeriesService.SetSpecialEpisodePoster(
            this.data.ListId, regularSeries.Id, episode.Id, request, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(SHA256.HashData(posterContent.Data), Convert.FromHexString(posterHash.Value));

        Assert.False(dbContext.SpecialEpisodePosters.Any(p => p.Id == poster.Id));

        var dbPoster = dbContext.SpecialEpisodePosters.FirstOrDefault(p => p.SpecialEpisode == episode);

        Assert.NotNull(dbPoster);
        Assert.Equal(posterContent.Data, dbPoster.Data);
        Assert.Equal(posterContent.Type, dbPoster.ContentType);
    }

    [Fact(DisplayName = "SetSpecialEpisodePoster from a URL should throw if the series isn't found")]
    public async Task SetSpecialEpisodePosterUrlSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyEpisodeId = Id.Create<SpecialEpisode>();
        var posterData = this.data.CreatePosterContent();

        var request = this.data.CreatePosterUrlRequest();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.SetSpecialEpisodePoster(
                this.data.ListId,
                dummyRegularSeriesId,
                dummyEpisodeId,
                request,
                TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);

        await this.data.PosterProvider
            .DidNotReceive()
            .FetchPoster(request, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "SetSpecialEpisodePoster from a URL should throw if the special episode isn't found")]
    public async Task SetSpecialEpisodePosterUrlEpisodeNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var dummyEpisodeId = Id.Create<SpecialEpisode>();
        var posterData = this.data.CreatePosterContent();

        var request = this.data.CreatePosterUrlRequest();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SpecialEpisodeNotFoundException>(() =>
            regularSeriesService.SetSpecialEpisodePoster(
                this.data.ListId, regularSeries.Id, dummyEpisodeId, request, TestContext.Current.CancellationToken));

        Assert.Equal(dummyEpisodeId, exception.EpisodeId);

        await this.data.PosterProvider
            .DidNotReceive()
            .FetchPoster(request, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "RemoveRegularSeriesPoster should remove the series poster")]
    public async Task RemoveRegularSeriesPoster()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var poster = await this.data.CreateRegularSeriesPoster(regularSeries, dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        await regularSeriesService.RemoveRegularSeriesPoster(
            this.data.ListId, regularSeries.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.False(dbContext.RegularSeriesPosters.Any(p => p.Id == poster.Id));
    }

    [Fact(DisplayName = "RemoveRegularSeriesPoster should not throw if poster isn't found")]
    public async Task RemoveRegularSeriesPosterNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var series = await this.data.CreateRegularSeries(dbContext);

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Record.ExceptionAsync(() =>
            regularSeriesService.RemoveRegularSeriesPoster(
                this.data.ListId, series.Id, TestContext.Current.CancellationToken));

        Assert.Null(exception);
    }

    [Fact(DisplayName = "RemoveRegularSeriesPoster should throw if the series isn't found")]
    public async Task RemoveRegularSeriesPosterSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyId = Id.Create<RegularSeries>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.RemoveRegularSeriesPoster(
                this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "RemoveSeasonPoster should remove the series poster")]
    public async Task RemoveSeasonPoster()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var part = regularSeries.Seasons.First().Parts.First();
        var poster = await this.data.CreateSeasonPoster(part, dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        await regularSeriesService.RemoveSeasonPoster(
            this.data.ListId, regularSeries.Id, part.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.False(dbContext.SeasonPosters.Any(p => p.Id == poster.Id));
    }

    [Fact(DisplayName = "RemoveSeasonPoster should not throw if poster isn't found")]
    public async Task RemoveSeasonPosterNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var part = regularSeries.Seasons.First().Parts.First();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Record.ExceptionAsync(() => regularSeriesService.RemoveSeasonPoster(
            this.data.ListId, regularSeries.Id, part.Id, TestContext.Current.CancellationToken));

        Assert.Null(exception);
    }

    [Fact(DisplayName = "RemoveSeasonPoster should throw if the series isn't found")]
    public async Task RemoveSeasonPosterSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyPartId = Id.Create<SeasonPart>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.RemoveSeasonPoster(
                this.data.ListId, dummyRegularSeriesId, dummyPartId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "RemoveSeasonPoster should throw if the season part isn't found")]
    public async Task RemoveSeasonPosterSeasonPartNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var dummyPartId = Id.Create<SeasonPart>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeasonPartNotFoundException>(() =>
            regularSeriesService.RemoveSeasonPoster(
                this.data.ListId, regularSeries.Id, dummyPartId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyPartId, exception.PartId);
    }

    [Fact(DisplayName = "RemoveSpecialEpisodePoster should remove the special episode poster")]
    public async Task RemoveSpecialEpisodePoster()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var episode = regularSeries.SpecialEpisodes.First();
        var poster = await this.data.CreateSpecialEpisodePoster(episode, dbContext);

        dbContext.ChangeTracker.Clear();

        // Act

        await regularSeriesService.RemoveSpecialEpisodePoster(
            this.data.ListId, regularSeries.Id, episode.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.False(dbContext.SpecialEpisodePosters.Any(p => p.Id == poster.Id));
    }

    [Fact(DisplayName = "RemoveSpecialEpisodePoster should not throw if poster isn't found")]
    public async Task RemoveSpecialEpisodePosterNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var episode = regularSeries.SpecialEpisodes.First();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Record.ExceptionAsync(() => regularSeriesService.RemoveSpecialEpisodePoster(
            this.data.ListId, regularSeries.Id, episode.Id, TestContext.Current.CancellationToken));

        Assert.Null(exception);
    }

    [Fact(DisplayName = "RemoveSpecialEpisodePoster should throw if the series isn't found")]
    public async Task RemoveSpecialEpisodePosterSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var dummyRegularSeriesId = Id.Create<RegularSeries>();
        var dummyEpisodeId = Id.Create<SpecialEpisode>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<RegularSeriesNotFoundException>(() =>
            regularSeriesService.RemoveSpecialEpisodePoster(
                this.data.ListId, dummyRegularSeriesId, dummyEpisodeId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyRegularSeriesId, exception.RegularSeriesId);
    }

    [Fact(DisplayName = "RemoveSpecialEpisodePoster should throw if the special episode isn't found")]
    public async Task RemoveSpecialEpisodePosterEpisodeNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var regularSeriesService = this.CreateRegularSeriesService(dbContext);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        var dummyEpisodeId = Id.Create<SpecialEpisode>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SpecialEpisodeNotFoundException>(() =>
            regularSeriesService.RemoveSpecialEpisodePoster(
                this.data.ListId, regularSeries.Id, dummyEpisodeId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyEpisodeId, exception.EpisodeId);
    }

    private RegularSeriesService CreateRegularSeriesService(CineasteDbContext dbContext) =>
        new(
            dbContext,
            new ListProvider(dbContext),
            this.data.PosterProvider,
            this.data.ImdbRatingUpdater,
            this.data.TmdbRatingUpdater,
            this.logger);
}
