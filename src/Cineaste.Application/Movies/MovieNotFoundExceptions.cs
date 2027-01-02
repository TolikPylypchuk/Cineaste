namespace Cineaste.Application.Movies;

public sealed class MovieNotFoundException(Id<Movie> movieId, Exception? innerException = null)
    : NotFoundException($"Movie with ID {movieId} not found", innerException)
{
    public Id<Movie> MovieId { get; } = movieId;
}

public sealed class TmdbMovieNotFoundException(TmdbId tmdbId, Exception? innerException = null)
    : NotFoundException($"Movie with ID {tmdbId} not found in TMDB", innerException)
{
    public TmdbId TmdbId { get; } = tmdbId;
}
