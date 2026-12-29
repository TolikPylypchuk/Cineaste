namespace Cineaste.Application.Franchises;

public sealed class FranchiseNotFoundException(
    Id<Franchise> franchiseId,
    Exception? innerException = null)
    : NotFoundException($"Franchise with ID {franchiseId} not found", innerException)
{
    public Id<Franchise> FranchiseId { get; } = franchiseId;
}

public sealed class FranchiseItemNotFoundException(
    Guid id,
    FranchiseItemType itemType,
    Exception? innerException = null)
    : NotFoundException($"Franchise item with ID {id} not found", innerException)
{
    public FranchiseItemNotFoundException(FranchiseItem franchiseItem, Exception? innerException = null)
        : this(GetItemId(franchiseItem), GetItemType(franchiseItem), innerException)
    { }

    public Guid ItemId { get; } = id;

    public FranchiseItemType ItemType { get; } = itemType;

    private static Guid GetItemId(FranchiseItem item) => item.Select(
            movie => movie.Id.Value,
            series => series.Id.Value,
            limitedSeries => limitedSeries.Id.Value,
            franchise => franchise.Id.Value);

    private static FranchiseItemType GetItemType(FranchiseItem item) => item.Select(
        movie => FranchiseItemType.Movie,
        series => FranchiseItemType.RegularSeries,
        series => FranchiseItemType.LimitedSeries,
        franchise => FranchiseItemType.Franchise);
}

public sealed class FranchiseItemWithNumberNotFoundException(
    Id<Franchise> franchiseId,
    int sequenceNumber,
    Exception? innerException = null)
    : NotFoundException($"Item #{sequenceNumber} of franchise with ID {franchiseId} not found", innerException)
{
    public Id<Franchise> FranchiseId { get; } = franchiseId;
    public int SequenceNumber { get; } = sequenceNumber;
}

public sealed class FranchiseItemsNotFoundException(
    IEnumerable<Id<Movie>> movieIds,
    IEnumerable<Id<RegularSeries>> regularSeriesIds,
    IEnumerable<Id<LimitedSeries>> limitedSeriesIds,
    IEnumerable<Id<Franchise>> franchiseIds,
    Exception? innerException = null)
    : NotFoundException($"Franchise items not found", innerException)
{
    public IReadOnlyCollection<Id<Movie>> MovieIds { get; } = movieIds.ToList().AsReadOnly();
    public IReadOnlyCollection<Id<RegularSeries>> RegularSeriesIds { get; } = regularSeriesIds.ToList().AsReadOnly();
    public IReadOnlyCollection<Id<LimitedSeries>> LimitedSeriesIds { get; } = limitedSeriesIds.ToList().AsReadOnly();
    public IReadOnlyCollection<Id<Franchise>> FranchiseIds { get; } = franchiseIds.ToList().AsReadOnly();
}
