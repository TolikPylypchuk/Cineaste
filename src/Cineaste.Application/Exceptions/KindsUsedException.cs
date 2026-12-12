namespace Cineaste.Application.Exceptions;

public sealed class MovieKindsUsedException(
    IReadOnlyCollection<Id<MovieKind>> kindIds,
    Exception? innerException = null)
    : Exception(
        kindIds.Count == 1
            ? $"Kind {kindIds.First()} is used and cannot be deleted"
            : $"Kinds {string.Join(", ", kindIds)} are used and cannot be deleted",
        innerException)
{
    public IReadOnlyCollection<Id<MovieKind>> KindIds { get; } = kindIds;
}

public sealed class SeriesKindsUsedException(
    IReadOnlyCollection<Id<SeriesKind>> kindIds,
    Exception? innerException = null)
    : Exception(
        kindIds.Count == 1
            ? $"Kind {kindIds.First()} is used and cannot be deleted"
            : $"Kinds {string.Join(", ", kindIds)} are used and cannot be deleted",
        innerException)
{
    public IReadOnlyCollection<Id<SeriesKind>> KindIds { get; } = kindIds;
}
