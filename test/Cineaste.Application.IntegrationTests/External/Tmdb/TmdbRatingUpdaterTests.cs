using Cineaste.Core.Domain.External.Tmdb;

using TMDbLib.Objects.TvShows;

namespace Cineaste.Application.External.Tmdb;

public sealed class TmdbRatingUpdaterTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<TmdbRatingUpdater> logger = XUnitLogger.Create<TmdbRatingUpdater>(output);

    [Fact(DisplayName = "UpdateTmdbRating should set the TMDB rating for a movie if it's found in TMDB")]
    public async Task UpdateTmdbRatingMovie()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        double rating = Random.Shared.NextDouble() * 10;

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetMovie(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TMDbLib.Objects.Movies.Movie?>(new() { VoteAverage = rating, VoteCount = 1 }));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var movie = await this.data.CreateMovie(dbContext);
        movie.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(movie, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal((decimal)rating, movie.TmdbRating?.Value);

        _ = tmdbDataProvider.Received().GetMovie(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "UpdateTmdbRating should unset the TMDB rating for a movie if it doesn't have a TMDB ID")]
    public async Task UpdateTmdbRatingMovieNull()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var movie = await this.data.CreateMovie(dbContext);

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(movie, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(movie.TmdbRating);

        _ = tmdbDataProvider.DidNotReceiveWithAnyArgs().GetMovie(Arg.Any<TmdbId>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "UpdateTmdbRating should unset the TMDB rating for a movie if it's not found in TMDB")]
    public async Task UpdateTmdbRatingMovieNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetMovie(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TMDbLib.Objects.Movies.Movie?>(null));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var movie = await this.data.CreateMovie(dbContext);
        movie.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(movie, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(movie.TmdbRating);

        _ = tmdbDataProvider.Received().GetMovie(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName =
        "UpdateTmdbRating should unset the TMDB rating for a movie if it doesn't have a rating in TMDB")]
    public async Task UpdateTmdbRatingMovieNoRating()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetMovie(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TMDbLib.Objects.Movies.Movie?>(new() { VoteAverage = 0.0, VoteCount = 0 }));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var movie = await this.data.CreateMovie(dbContext);
        movie.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(movie, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(movie.TmdbRating);

        _ = tmdbDataProvider.Received().GetMovie(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "UpdateTmdbRating should set the TMDB rating for a regular series if it's found in TMDB")]
    public async Task UpdateTmdbRatingRegularSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        double rating = Random.Shared.NextDouble() * 10;

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetTvShow(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TvShow?>(new() { VoteAverage = rating, VoteCount = 1 }));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        regularSeries.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(regularSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal((decimal)rating, regularSeries.TmdbRating?.Value);

        _ = tmdbDataProvider.Received().GetTvShow(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName =
        "UpdateTmdbRating should unset the TMDB rating for a regular series if it doesn't have a TMDB ID")]
    public async Task UpdateTmdbRatingRegularSeriesNull()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(regularSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(regularSeries.TmdbRating);

        _ = tmdbDataProvider.DidNotReceiveWithAnyArgs().GetTvShow(Arg.Any<TmdbId>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "UpdateTmdbRating should unset the TMDB rating for a regular series if it's not found in TMDB")]
    public async Task UpdateTmdbRatingRegularSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetTvShow(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TvShow?>(null));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        regularSeries.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(regularSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(regularSeries.TmdbRating);

        _ = tmdbDataProvider.Received().GetTvShow(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName =
        "UpdateTmdbRating should unset the TMDB rating for a regular series if it doesn't have a rating in TMDB")]
    public async Task UpdateTmdbRatingRegularSeriesNoRating()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetMovie(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TMDbLib.Objects.Movies.Movie?>(new() { VoteAverage = 0.0, VoteCount = 0 }));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        regularSeries.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(regularSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(regularSeries.TmdbRating);

        _ = tmdbDataProvider.Received().GetTvShow(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName = "UpdateTmdbRating should set the TMDB rating for a limited series if it's found in TMDB")]
    public async Task UpdateTmdbRatingLimitedSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        double rating = Random.Shared.NextDouble() * 10;

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetTvShow(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TvShow?>(new() { VoteAverage = rating, VoteCount = 1 }));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);
        limitedSeries.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(limitedSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal((decimal)rating, limitedSeries.TmdbRating?.Value);

        _ = tmdbDataProvider.Received().GetTvShow(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName =
        "UpdateTmdbRating should unset the TMDB rating for a limited series if it doesn't have a TMDB ID")]
    public async Task UpdateTmdbRatingLimitedSeriesNull()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(limitedSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(limitedSeries.TmdbRating);

        _ = tmdbDataProvider.DidNotReceiveWithAnyArgs().GetTvShow(Arg.Any<TmdbId>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "UpdateTmdbRating should unset the TMDB rating for a limited series if it's not found in TMDB")]
    public async Task UpdateTmdbRatingLimitedSeriesNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetTvShow(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TvShow?>(null));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);
        limitedSeries.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(limitedSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(limitedSeries.TmdbRating);

        _ = tmdbDataProvider.Received().GetTvShow(tmdbId, TestContext.Current.CancellationToken);
    }

    [Fact(DisplayName =
        "UpdateTmdbRating should unset the TMDB rating for a limited series if it doesn't have a rating in TMDB")]
    public async Task UpdateTmdbRatingLimitedSeriesNoRating()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();

        var tmdbId = new TmdbId(2);

        var tmdbDataProvider = Substitute.For<ITmdbDataProvider>();

        tmdbDataProvider.GetMovie(tmdbId, TestContext.Current.CancellationToken)
            .Returns(Task.FromResult<TMDbLib.Objects.Movies.Movie?>(new() { VoteAverage = 0.0, VoteCount = 0 }));

        var imdbRatingUpdater = this.CreateTmdbRatingUpdater(tmdbDataProvider);

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);
        limitedSeries.TmdbId = tmdbId;

        // Act

        await imdbRatingUpdater.UpdateTmdbRating(limitedSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(limitedSeries.TmdbRating);

        _ = tmdbDataProvider.Received().GetTvShow(tmdbId, TestContext.Current.CancellationToken);
    }

    private TmdbRatingUpdater CreateTmdbRatingUpdater(ITmdbDataProvider tmdbDataProvider) =>
        new(tmdbDataProvider, this.logger);
}
