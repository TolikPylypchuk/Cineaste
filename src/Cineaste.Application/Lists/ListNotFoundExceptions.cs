namespace Cineaste.Application.Lists;

public sealed class ListNotFoundException(
    Id<CineasteList> listId,
    Exception? innerException = null)
    : NotFoundException($"List with ID {listId} not found", innerException)
{
    public Id<CineasteList> ListId { get; } = listId;
}

public sealed class ListItemNotFoundException(
    Guid itemId,
    Exception? innerException = null)
    : NotFoundException($"List item with ID {itemId} not found", innerException)
{
    public Guid ItemId { get; } = itemId;
}
