namespace Cineaste.Application.Kinds;

public sealed class MovieKindNotFoundException(
    Id<MovieKind> kindId,
    Exception? innerException = null)
    : NotFoundException($"Movie kind with ID {kindId} not found", innerException)
{
    public Id<MovieKind> KindId { get; } = kindId;
}

public sealed class SeriesKindNotFoundException(
    Id<SeriesKind> kindId,
    Exception? innerException = null)
    : NotFoundException($"Series kind with ID {kindId} not found", innerException)
{
    public Id<SeriesKind> KindId { get; } = kindId;
}
