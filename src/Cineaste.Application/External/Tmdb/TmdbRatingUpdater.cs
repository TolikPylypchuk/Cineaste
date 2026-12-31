using TMDbLib.Objects.TvShows;

namespace Cineaste.Application.External.Tmdb;

internal sealed partial class TmdbRatingUpdater(
    ITmdbDataProvider tmdbDataProvider,
    ILogger<TmdbRatingUpdater> logger) : ITmdbRatingUpdater
{
    private readonly ITmdbDataProvider tmdbDataProvider = tmdbDataProvider;

    public async Task UpdateTmdbRating(Movie movie, CancellationToken token = default)
    {
        try
        {
            var tmdbMovie = movie.TmdbId is TmdbId tmdbId
                ? await tmdbDataProvider.GetMovie(tmdbId, token)
                : null;

            movie.TmdbRating = tmdbMovie is { VoteCount: > 0, VoteAverage: double rating }
                ? new((decimal)rating)
                : null;
        } catch (Exception e)
        {
            this.LogMovieException(e);
        }
    }

    public async Task UpdateTmdbRating(RegularSeries regularSeries, CancellationToken token = default)
    {
        try
        {
            var tvShow = await this.UpdateTmdbRatingForTvShow(regularSeries, token);

            if (tvShow is not null && regularSeries.TmdbId is TmdbId tmdbId)
            {
                foreach (var (season, tmdbTvSeason) in regularSeries.Seasons
                    .OrderBy(s => s.SequenceNumber)
                    .Zip(tvShow.Seasons?.OrderBy(s => s.SeasonNumber).Where(s => s.SeasonNumber > 0) ?? []))
                {
                    season.TmdbRating = tmdbTvSeason is { VoteAverage: double rating } && rating > 0.0
                        ? new((decimal)rating)
                        : null;
                }

                foreach (var episode in regularSeries.SpecialEpisodes)
                {
                    if (episode.TmdbSpecialEpisode is TmdbSpecialEpisode tmdbEpisode)
                    {
                        var tmdbTvEpisode = await this.tmdbDataProvider
                            .GetTvEpisode(tmdbId, tmdbEpisode.SeasonNumber, tmdbEpisode.EpisodeNumber, token);

                        episode.TmdbRating = tmdbTvEpisode is { VoteCount: > 0, VoteAverage: double rating }
                            ? new((decimal)rating)
                            : null;
                    }
                }
            }
        } catch (Exception e)
        {
            this.LogRegularSeriesException(e);
        }
    }

    public async Task UpdateTmdbRating(LimitedSeries limitedSeries, CancellationToken token = default)
    {
        try
        {
            await this.UpdateTmdbRatingForTvShow(limitedSeries, token);
        } catch (Exception e)
        {
            this.LogLimitedSeriesException(e);
        }
    }

    private async Task<TvShow?> UpdateTmdbRatingForTvShow(ITmdbEntity entity, CancellationToken token)
    {
        var tmdbTvShow = entity.TmdbId is TmdbId tmdbId
            ? await tmdbDataProvider.GetTvShow(tmdbId, token)
            : null;

        entity.TmdbRating = tmdbTvShow is { VoteCount: > 0, VoteAverage: double rating }
            ? new((decimal)rating)
            : null;

        return tmdbTvShow;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Exception when getting a movie from TMDB")]
    private partial void LogMovieException(Exception e);

    [LoggerMessage(Level = LogLevel.Error, Message = "Exception when getting a regular series from TMDB")]
    private partial void LogRegularSeriesException(Exception e);

    [LoggerMessage(Level = LogLevel.Error, Message = "Exception when getting a limited series from TMDB")]
    private partial void LogLimitedSeriesException(Exception e);
}
