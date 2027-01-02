namespace Cineaste.Application.External.Tmdb;

using TmdbMovie = TMDbLib.Objects.Movies.Movie;

public interface ITmdbRatingUpdater
{
    Task UpdateTmdbRating(Movie movie, CancellationToken token);

    Task UpdateTmdbRating(RegularSeries regularSeries, CancellationToken token);

    Task UpdateTmdbRating(LimitedSeries limitedSeries, CancellationToken token);

    void SetTmdbRating(Movie movie, TmdbMovie? tmdbMovie);
}
