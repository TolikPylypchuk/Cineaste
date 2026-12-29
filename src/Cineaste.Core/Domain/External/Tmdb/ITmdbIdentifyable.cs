namespace Cineaste.Core.Domain.External.Tmdb;

public interface ITmdbIdentifyable
{
    TmdbId? TmdbId { get; set; }
    TmdbRating? TmdbRating { get; set; }
}
