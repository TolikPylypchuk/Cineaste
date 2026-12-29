namespace Cineaste.Application.Series;

public sealed class LimitedSeriesNotFoundException(
    Id<LimitedSeries> limitedSeriesId,
    Exception? innerException = null)
    : NotFoundException($"Limited series with ID {limitedSeriesId} not found", innerException)
{
    public Id<LimitedSeries> LimitedSeriesId { get; } = limitedSeriesId;
}

public sealed class RegularSeriesNotFoundException(
    Id<RegularSeries> seriesId,
    Exception? innerException = null)
    : NotFoundException($"Regular series with ID {seriesId} not found", innerException)
{
    public Id<RegularSeries> RegularSeriesId { get; } = seriesId;
}

public sealed class SeasonPartNotFoundException(
    Id<SeasonPart> partId,
    Exception? innerException = null)
    : NotFoundException($"Season part with ID {partId} not found", innerException)
{
    public Id<SeasonPart> PartId { get; } = partId;
}

public sealed class SpecialEpisodeNotFoundException(
    Id<SpecialEpisode> episodeId,
    Exception? innerException = null)
    : NotFoundException($"Special episode with ID {episodeId} not found", innerException)
{
    public Id<SpecialEpisode> EpisodeId { get; } = episodeId;
}
