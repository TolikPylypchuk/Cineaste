namespace Cineaste.Application.Posters;

public interface IPosterUrlProvider
{
    [return: NotNullIfNotNull(nameof(posterHash))]
    string? GetPosterUrl(Id<Movie> movieId, PosterHash? posterHash);

    [return: NotNullIfNotNull(nameof(posterHash))]
    string? GetPosterUrl(Id<RegularSeries> seriesId, PosterHash? posterHash);

    [return: NotNullIfNotNull(nameof(posterHash))]
    string? GetPosterUrl(Id<RegularSeries> seriesId, Id<SeasonPart> periodId, PosterHash? posterHash);

    [return: NotNullIfNotNull(nameof(posterHash))]
    string? GetPosterUrl(Id<RegularSeries> seriesId, Id<SpecialEpisode> episodeId, PosterHash? posterHash);

    [return: NotNullIfNotNull(nameof(posterHash))]
    string? GetPosterUrl(Id<LimitedSeries> limitedSeriesId, PosterHash? posterHash);

    [return: NotNullIfNotNull(nameof(posterHash))]
    string? GetPosterUrl(Id<Franchise> franchiseId, PosterHash? posterHash);
}
