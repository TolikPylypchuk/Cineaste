namespace Cineaste.Application.Movies;

public sealed class MovieNotFoundException(
    Id<Movie> movieId,
    Exception? innerException = null)
    : NotFoundException($"Movie with ID {movieId} not found", innerException)
{
    public Id<Movie> MovieId { get; } = movieId;
}
