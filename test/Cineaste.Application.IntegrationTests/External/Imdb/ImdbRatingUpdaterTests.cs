using Cineaste.Core.Domain.External.Imdb;

namespace Cineaste.Application.External.Imdb;

public sealed class ImdbRatingUpdaterTests(DbFixture dbFixture)
    : TestClassBase(dbFixture)
{
    [Fact(DisplayName = "UpdateImdbRating should set the IMDb rating for a movie if it's in the database")]
    public async Task UpdateImdbRatingMovie()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var imdbRatingUpdater = this.CreateImdbRatingUpdater(dbContext);

        var imdbId = new ImdbId("tt1234567890");

        var movie = await this.data.CreateMovie(dbContext);
        movie.ImdbId = imdbId;

        var rating = new ImdbRating((decimal)(Random.Shared.NextDouble() * 10));

        dbContext.SavedImdbRatings.Add(new() { Id = imdbId, Rating = rating, VoteCount = 1 });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act

        await imdbRatingUpdater.UpdateImdbRating(movie, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(rating, movie.ImdbRating);
    }

    [Fact(DisplayName = "UpdateImdbRating should unset the IMDb rating for a movie if it's not in the database")]
    public async Task UpdateImdbRatingMovieNull()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var imdbRatingUpdater = this.CreateImdbRatingUpdater(dbContext);

        var imdbId = new ImdbId("tt1234567891");

        var movie = await this.data.CreateMovie(dbContext);
        movie.ImdbId = imdbId;

        // Act

        await imdbRatingUpdater.UpdateImdbRating(movie, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(movie.ImdbRating);
    }

    [Fact(DisplayName = "UpdateImdbRating should set the IMDb rating for a regular series if it's in the database")]
    public async Task UpdateImdbRatingRegularSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var imdbRatingUpdater = this.CreateImdbRatingUpdater(dbContext);

        var imdbId = new ImdbId("tt1234567892");

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        regularSeries.ImdbId = imdbId;

        var rating = new ImdbRating((decimal)(Random.Shared.NextDouble() * 10));

        dbContext.SavedImdbRatings.Add(new() { Id = imdbId, Rating = rating, VoteCount = 1 });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act

        await imdbRatingUpdater.UpdateImdbRating(regularSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(rating, regularSeries.ImdbRating);
    }

    [Fact(DisplayName =
        "UpdateImdbRating should unset the IMDb rating for a regular series if it's not in the database")]
    public async Task UpdateImdbRatingRegularSeriesNull()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var imdbRatingUpdater = this.CreateImdbRatingUpdater(dbContext);

        var imdbId = new ImdbId("tt1234567893");

        var regularSeries = await this.data.CreateRegularSeries(dbContext);
        regularSeries.ImdbId = imdbId;

        // Act

        await imdbRatingUpdater.UpdateImdbRating(regularSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(regularSeries.ImdbRating);
    }

    [Fact(DisplayName = "UpdateImdbRating should set the IMDb rating for a limited series if it's in the database")]
    public async Task UpdateImdbRatingLimitedSeries()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var imdbRatingUpdater = this.CreateImdbRatingUpdater(dbContext);

        var imdbId = new ImdbId("tt1234567894");

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);
        limitedSeries.ImdbId = imdbId;

        var rating = new ImdbRating((decimal)(Random.Shared.NextDouble() * 10));

        dbContext.SavedImdbRatings.Add(new() { Id = imdbId, Rating = rating, VoteCount = 1 });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act

        await imdbRatingUpdater.UpdateImdbRating(limitedSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(rating, limitedSeries.ImdbRating);
    }

    [Fact(DisplayName =
        "UpdateImdbRating should unset the IMDb rating for a limited series if it's not in the database")]
    public async Task UpdateImdbRatingLimitedSeriesNull()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var imdbRatingUpdater = this.CreateImdbRatingUpdater(dbContext);

        var imdbId = new ImdbId("tt1234567895");

        var limitedSeries = await this.data.CreateLimitedSeries(dbContext);
        limitedSeries.ImdbId = imdbId;

        // Act

        await imdbRatingUpdater.UpdateImdbRating(limitedSeries, TestContext.Current.CancellationToken);

        // Assert

        Assert.Null(limitedSeries.ImdbRating);
    }

    private ImdbRatingUpdater CreateImdbRatingUpdater(CineasteDbContext dbContext) =>
        new(dbContext);
}
