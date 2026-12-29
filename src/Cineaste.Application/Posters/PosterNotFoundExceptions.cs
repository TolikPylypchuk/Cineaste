namespace Cineaste.Application.Posters;

public sealed class LimitedSeriesPosterNotFoundException(
    Id<LimitedSeries> limitedSeriesId,
    Exception? innerException = null)
    : NotFoundException($"Poster for limited series with ID {limitedSeriesId} not found", innerException)
{
    public Id<LimitedSeries> LimitedSeriesId { get; } = limitedSeriesId;
}

public sealed class MoviePosterNotFoundException(
    Id<Movie> movieId,
    Exception? innerException = null)
    : NotFoundException($"Poster for movie with ID {movieId} not found", innerException)
{
    public Id<Movie> MovieId { get; } = movieId;
}

public sealed class RegularSeriesPosterNotFoundException(
    Id<RegularSeries> seriesId,
    Exception? innerException = null)
    : NotFoundException($"Poster for regular series with ID {seriesId} not found", innerException)
{
    public Id<RegularSeries> RegularSeriesId { get; } = seriesId;
}

public sealed class SeasonPosterNotFoundException(
    Id<SeasonPart> partId,
    Exception? innerException = null)
    : NotFoundException($"Poster for season part with ID {partId} not found", innerException)
{
    public Id<SeasonPart> PartId { get; } = partId;
}

public sealed class SpecialEpisodePosterNotFoundException(
    Id<SpecialEpisode> episodeId,
    Exception? innerException = null)
    : NotFoundException($"Poster for special episode with ID {episodeId} not found", innerException)
{
    public Id<SpecialEpisode> EpisodeId { get; } = episodeId;
}

public sealed class FranchisePosterNotFoundException(
    Id<Franchise> franchiseId,
    Exception? innerException = null)
    : NotFoundException($"Poster for franchise with ID {franchiseId} not found", innerException)
{
    public Id<Franchise> FranchiseId { get; } = franchiseId;
}
