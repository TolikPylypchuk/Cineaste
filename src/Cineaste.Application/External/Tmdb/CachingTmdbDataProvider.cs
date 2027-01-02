using System.Text.Json;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

using TMDbLib.Objects.Collections;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.TvShows;
using TMDbLib.Utilities.Serializer;

using Movie = TMDbLib.Objects.Movies.Movie;

namespace Cineaste.Application.External.Tmdb;

internal sealed class CachingTmdbDataProvider(
    ITmdbDataProvider provider,
    IDistributedCache cache,
    ITMDbSerializer serializer,
    IOptions<TmdbOptions> tmdbOptions) : ITmdbDataProvider
{
    private readonly ITmdbDataProvider provider = provider;
    private readonly IDistributedCache cache = cache;
    private readonly ITMDbSerializer serializer = serializer;

    private readonly DistributedCacheEntryOptions cacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(tmdbOptions.Value.CacheExpirationSeconds)
    };

    public bool IsAvailable =>
        this.provider.IsAvailable;

    public Task<Movie?> GetMovie(
        TmdbId tmdbId,
        CancellationToken token,
        MovieMethods movieMethods = MovieMethods.Undefined) =>
        this.Get(tmdbId, (tmdbId, token) => this.provider.GetMovie(tmdbId, token, movieMethods), token);

    public Task<TvShow?> GetTvShow(TmdbId tmdbId, CancellationToken token = default) =>
        this.Get(tmdbId, this.provider.GetTvShow, token);

    public Task<TvSeason?> GetTvSeason(TmdbId tmdbId, int season, CancellationToken token = default) =>
        this.Get(tmdbId, (id, token) => this.provider.GetTvSeason(id, season, token), token);

    public Task<TvEpisode?> GetTvEpisode(TmdbId tmdbId, int season, int episode, CancellationToken token = default) =>
        this.Get(tmdbId, (id, token) => this.provider.GetTvEpisode(id, season, episode, token), token);

    public Task<Collection?> GetCollection(TmdbId tmdbId, CancellationToken token = default) =>
        this.Get(tmdbId, this.provider.GetCollection, token);

    public async Task<T?> Get<T>(
        TmdbId tmdbId,
        Func<TmdbId, CancellationToken, Task<T?>> getValue,
        CancellationToken token)
        where T : class
    {
        string cacheKey = $"{typeof(T).Name}:{tmdbId.Value}";

        var cachedValue = await cache.GetAsync(cacheKey, token);

        if (cachedValue is not null)
        {
            await this.cache.RefreshAsync(cacheKey, token);
            return this.serializer.Deserialize<T>(new MemoryStream(cachedValue));
        }

        var value = await getValue(tmdbId, token);

        if (value is not null)
        {
            var stream = new MemoryStream();
            this.serializer.Serialize(stream, value);

            await this.cache.SetAsync(cacheKey, stream.GetBuffer(), this.cacheOptions, token);
        }

        return value;
    }
}
