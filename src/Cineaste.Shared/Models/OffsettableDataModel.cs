namespace Cineaste.Shared.Models;

public sealed record OffsettableDataModel<T>(ImmutableList<T> Items, OffsetMetadata Metadata) : DataModel<T>(Items);

public sealed record OffsetMetadata(int Offset, int Size, int TotalItems);
