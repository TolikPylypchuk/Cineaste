using TMDbLib.Client;
using TMDbLib.Objects.Collections;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.TvShows;

using Movie = TMDbLib.Objects.Movies.Movie;

namespace Cineaste.Application.External.Tmdb;

internal sealed partial class TmdbDataProvider : ITmdbDataProvider
{
    private readonly TMDbClient? tmdbClient;
    private readonly ILogger<TmdbDataProvider> logger;

    public bool IsAvailable =>
        this.tmdbClient is not null;

    public TmdbDataProvider(TMDbClient? tmdbClient, ILogger<TmdbDataProvider> logger)
    {
        this.tmdbClient = tmdbClient;
        this.logger = logger;

        if (tmdbClient is null)
        {
            this.LogTmdbIntegrationUnavailable();
        }
    }

    public async Task<Movie?> GetMovie(
        TmdbId tmdbId,
        CancellationToken token,
        MovieMethods movieMethods = MovieMethods.Undefined)
    {
        var tmdbClient = await this.InitTmdbClient();
        return await tmdbClient.GetMovieAsync(tmdbId.Value, movieMethods, cancellationToken: token);
    }

    public async Task<TvShow?> GetTvShow(TmdbId tmdbId, CancellationToken token = default)
    {
        var tmdbClient = await this.InitTmdbClient();
        return await tmdbClient.GetTvShowAsync(tmdbId.Value, cancellationToken: token);
    }

    public async Task<TvSeason?> GetTvSeason(TmdbId tmdbId, int season, CancellationToken token = default)
    {
        var tmdbClient = await this.InitTmdbClient();
        return await tmdbClient.GetTvSeasonAsync(tmdbId.Value, season, cancellationToken: token);
    }

    public async Task<TvEpisode?> GetTvEpisode(
        TmdbId tmdbId,
        int season,
        int episode,
        CancellationToken token = default)
    {
        var tmdbClient = await this.InitTmdbClient();
        return await tmdbClient.GetTvEpisodeAsync(tmdbId.Value, season, episode, cancellationToken: token);
    }

    public async Task<Collection?> GetCollection(TmdbId tmdbId, CancellationToken token = default)
    {
        var tmdbClient = await this.InitTmdbClient();
        return await tmdbClient.GetCollectionAsync(tmdbId.Value, cancellationToken: token);
    }

    private async Task<TMDbClient> InitTmdbClient()
    {
        if (this.tmdbClient is null)
        {
            throw new TmdbIntegrationNotConfiguredException();
        }

        if (!this.tmdbClient.HasConfig)
        {
            await this.tmdbClient.GetConfigAsync();
            this.LogFetchedTmdbApiConfig();
        }

        return this.tmdbClient;
    }

    [LoggerMessage(
        Level = LogLevel.Warning, Message = "TMDB integration is not available because it was not configured")]
    private partial void LogTmdbIntegrationUnavailable();

    [LoggerMessage(Level = LogLevel.Debug, Message = "Fetched the TMDB API configuration")]
    private partial void LogFetchedTmdbApiConfig();
}
