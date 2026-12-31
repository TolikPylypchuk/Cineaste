using System.Diagnostics.CodeAnalysis;

using Cineaste.Application.Posters;

namespace Cineaste.Posters;

public sealed class PosterUrlProvider : IPosterUrlProvider
{
    [return: NotNullIfNotNull(nameof(posterHash))]
    public string? GetPosterUrl(Id<Movie> movieId, PosterHash? posterHash) =>
        posterHash is not null
            ? $"/api/movies/{movieId}/poster?h={posterHash}"
            : null;

    [return: NotNullIfNotNull(nameof(posterHash))]
    public string? GetPosterUrl(Id<RegularSeries> seriesId, PosterHash? posterHash) =>
        posterHash is not null
            ? $"/api/regular-series/{seriesId}/poster?h={posterHash}"
            : null;

    [return: NotNullIfNotNull(nameof(posterHash))]
    public string? GetPosterUrl(Id<RegularSeries> seriesId, Id<SeasonPart> periodId, PosterHash? posterHash) =>
        posterHash is not null
            ? $"/api/regular-series/{seriesId}/seasons/periods/{periodId}/poster?h={posterHash}"
            : null;

    [return: NotNullIfNotNull(nameof(posterHash))]
    public string? GetPosterUrl(Id<RegularSeries> seriesId, Id<SpecialEpisode> episodeId, PosterHash? posterHash) =>
        posterHash is not null
            ? $"/api/regular-series/{seriesId}/special-episodes/{episodeId}/poster?h={posterHash}"
            : null;

    [return: NotNullIfNotNull(nameof(posterHash))]
    public string? GetPosterUrl(Id<LimitedSeries> limitedSeriesId, PosterHash? posterHash) =>
        posterHash is not null
            ? $"/api/limited-series/{limitedSeriesId}/poster?h={posterHash}"
            : null;

    [return: NotNullIfNotNull(nameof(posterHash))]
    public string? GetPosterUrl(Id<Franchise> franchiseId, PosterHash? posterHash) =>
        posterHash is not null
            ? $"/api/franchises/{franchiseId}/poster?h={posterHash}"
            : null;
}
