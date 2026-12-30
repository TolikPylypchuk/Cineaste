namespace Cineaste.Core.Domain.External.Tmdb;

public interface ITmdbEntity
{
    TmdbId? TmdbId { get; set; }
    TmdbRating? TmdbRating { get; set; }
}
