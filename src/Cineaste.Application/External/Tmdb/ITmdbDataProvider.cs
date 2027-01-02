using TMDbLib.Objects.Collections;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.TvShows;

using Movie = TMDbLib.Objects.Movies.Movie;

namespace Cineaste.Application.External.Tmdb;

public interface ITmdbDataProvider
{
    bool IsAvailable { get; }

    Task<Movie?> GetMovie(
        TmdbId tmdbId,
        CancellationToken token,
        MovieMethods movieMethods = MovieMethods.Undefined);

    Task<TvShow?> GetTvShow(TmdbId tmdbId, CancellationToken token = default);

    Task<TvSeason?> GetTvSeason(TmdbId tmdbId, int season, CancellationToken token = default);

    Task<TvEpisode?> GetTvEpisode(TmdbId tmdbId, int season, int episode, CancellationToken token = default);

    Task<Collection?> GetCollection(TmdbId tmdbId, CancellationToken token = default);
}
