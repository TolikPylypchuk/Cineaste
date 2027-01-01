using Cineaste.Application.Kinds;
using Cineaste.Shared.Models.Movies;

namespace Cineaste.Application.Movies;

public class MovieServiceTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<MovieService> logger = XUnitLogger.Create<MovieService>(output);

    [Fact(DisplayName = "GetMovie should return the correct movie")]
    public async Task GetMovieShouldReturnCorrectMovie()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);

        // Act

        var model = await movieService.GetMovie(this.data.ListId, movie.Id, TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(movie, model);

        Assert.Equal(movie.Id.Value, model.Id);
        Assert.Equal(movie.Year, model.Year);
        Assert.Equal(movie.IsWatched, model.IsWatched);
        Assert.Equal(movie.IsReleased, model.IsReleased);
        Assert.Equal(movie.Kind.Id.Value, model.Kind.Id);
        Assert.Equal(movie.ImdbId?.Value, model.ImdbId);
        Assert.Equal(movie.RottenTomatoesId?.Value, model.RottenTomatoesId);
    }

    [Fact(DisplayName = "GetMovie should throw if movie isn't found")]
    public async Task GetMovieShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var dummyId = Id.Create<Movie>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<MovieNotFoundException>(() =>
            movieService.GetMovie(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.MovieId);
    }

    [Fact(DisplayName = "AddMovie should put it into the database")]
    public async Task AddMovieShouldPutItIntoDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var request = this.CreateMovieRequest();

        // Act

        var model = await movieService.AddMovie(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var movie = await dbContext.Movies.FindAsync([Id.For<Movie>(model.Id)], TestContext.Current.CancellationToken);

        Assert.NotNull(movie);

        AssertTitles(request, movie);

        Assert.Equal(request.Year, movie.Year);
        Assert.Equal(request.IsWatched, movie.IsWatched);
        Assert.Equal(request.IsReleased, movie.IsReleased);
        Assert.Equal(request.KindId, movie.Kind.Id.Value);
        Assert.Equal(request.ImdbId, movie.ImdbId?.Value);
        Assert.Equal(request.RottenTomatoesId, movie.RottenTomatoesId?.Value);
    }

    [Fact(DisplayName = "AddMovie should return a correct model")]
    public async Task AddMovieShouldReturnCorrectModel()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var request = this.CreateMovieRequest();

        // Act

        var model = await movieService.AddMovie(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(request, model);

        Assert.Equal(request.Year, model.Year);
        Assert.Equal(request.IsWatched, model.IsWatched);
        Assert.Equal(request.IsReleased, model.IsReleased);
        Assert.Equal(request.KindId, model.Kind.Id);
        Assert.Equal(request.ImdbId, model.ImdbId);
        Assert.Equal(request.RottenTomatoesId, model.RottenTomatoesId);
    }

    [Fact(DisplayName = "AddMovie should throw if the kind is not found")]
    public async Task AddMovieShouldThrowIfKindNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var dummyKindId = Id.Create<MovieKind>();
        var request = this.CreateMovieRequest() with { KindId = dummyKindId.Value };

        // Act + Assert

        var exception = await Assert.ThrowsAsync<MovieKindNotFoundException>(() =>
            movieService.AddMovie(this.data.ListId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyKindId, exception.KindId);
    }

    [Fact(DisplayName = "UpdateMovie should update it in the database")]
    public async Task UpdateMovieShouldUpdateItInDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);

        var request = this.CreateMovieRequest();

        // Act

        var model = await movieService.UpdateMovie(
            this.data.ListId, movie.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbMovie = await dbContext.Movies.FindAsync(
            [Id.For<Movie>(model.Id)], TestContext.Current.CancellationToken);

        Assert.NotNull(dbMovie);

        AssertTitles(request, dbMovie);

        Assert.Equal(request.Year, dbMovie.Year);
        Assert.Equal(request.IsWatched, dbMovie.IsWatched);
        Assert.Equal(request.IsReleased, dbMovie.IsReleased);
        Assert.Equal(request.KindId, dbMovie.Kind.Id.Value);
        Assert.Equal(request.ImdbId, dbMovie.ImdbId?.Value);
        Assert.Equal(request.RottenTomatoesId, dbMovie.RottenTomatoesId?.Value);
    }

    [Fact(DisplayName = "UpdateMovie should return a correct model")]
    public async Task UpdateMovieShouldReturnCorrectModel()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);

        var request = this.CreateMovieRequest();

        // Act

        var model = await movieService.UpdateMovie(
            this.data.ListId, movie.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(request, model);

        Assert.Equal(request.Year, model.Year);
        Assert.Equal(request.IsWatched, model.IsWatched);
        Assert.Equal(request.IsReleased, model.IsReleased);
        Assert.Equal(request.KindId, model.Kind.Id);
        Assert.Equal(request.ImdbId, model.ImdbId);
        Assert.Equal(request.RottenTomatoesId, model.RottenTomatoesId);
    }

    [Fact(DisplayName = "UpdateMovie should throw if not found")]
    public async Task UpdateMovieShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);

        var request = this.CreateMovieRequest();
        var dummyId = Id.Create<Movie>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<MovieNotFoundException>(() =>
            movieService.UpdateMovie(this.data.ListId, dummyId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.MovieId);
    }

    [Fact(DisplayName = "RemoveMovie should remote it from the database")]
    public async Task RemoveMovieShouldRemoveItFromDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);

        // Act

        await movieService.RemoveMovie(this.data.ListId, movie.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.Movies.All(m => m.Id != movie.Id));
    }

    [Fact(DisplayName = "RemoveMovie should throw if movie isn't found")]
    public async Task RemoveMovieShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var movieService = this.CreateMovieService(dbContext);

        var dummyId = Id.Create<Movie>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<MovieNotFoundException>(() =>
            movieService.RemoveMovie(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.MovieId);
    }

    private MovieService CreateMovieService(CineasteDbContext dbContext) =>
        new(
            dbContext,
            new ListProvider(dbContext),
            this.data.PosterProvider,
            this.data.PosterUrlProvider,
            this.data.ImdbRatingUpdater,
            this.data.TmdbRatingUpdater,
            this.logger);

    private MovieRequest CreateMovieRequest() =>
        new(
            ImmutableList.Create(new TitleRequest("Test", 1)).AsValue(),
            ImmutableList.Create(new TitleRequest("Original Test", 1)).AsValue(),
            1999,
            false,
            true,
            this.data.MovieKindId.Value,
            "tt12345678",
            null,
            null,
            null);
}
