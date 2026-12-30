namespace Cineaste.Application.External.Tmdb;

internal sealed class TmdbRatingUpdater(ITmdbDataProvider tmdbDataProvider) : ITmdbRatingUpdater
{
    private readonly ITmdbDataProvider tmdbDataProvider = tmdbDataProvider;

    public async Task UpdateTmdbRating(Movie movie, CancellationToken token = default)
    {
        var tmdbMovie = movie.TmdbId.HasValue
            ? await tmdbDataProvider.GetMovie(movie.TmdbId.Value, token)
            : null;

        movie.TmdbRating = tmdbMovie is { VoteCount: > 0, VoteAverage: double rating }
            ? new((decimal)rating)
            : null;
    }

    public Task UpdateTmdbRating(RegularSeries regularSeries, CancellationToken token = default) =>
        this.UpdateTmdbRatingForTvShow(regularSeries, token);

    public Task UpdateTmdbRating(LimitedSeries limitedSeries, CancellationToken token = default) =>
        this.UpdateTmdbRatingForTvShow(limitedSeries, token);

    private async Task UpdateTmdbRatingForTvShow(ITmdbEntity entity, CancellationToken token)
    {
        var tmdbShow = entity.TmdbId.HasValue
            ? await tmdbDataProvider.GetTvShow(entity.TmdbId.Value, token)
            : null;

        entity.TmdbRating = tmdbShow is { VoteCount: > 0, VoteAverage: double rating }
            ? new((decimal)rating)
            : null;
    }
}
