namespace Cineaste.Application.External.Tmdb;

public interface ITmdbRatingUpdater
{
    Task UpdateTmdbRating(Movie movie, CancellationToken token = default);

    Task UpdateTmdbRating(RegularSeries regularSeries, CancellationToken token = default);

    Task UpdateTmdbRating(LimitedSeries limitedSeries, CancellationToken token = default);
}
