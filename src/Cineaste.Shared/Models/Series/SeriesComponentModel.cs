namespace Cineaste.Shared.Models.Series;

public closed record SeriesComponentModel : IIdentifyableModel, ITitledModel
{
    public abstract Guid Id { get; init; }

    public abstract ImmutableList<TitleModel> Titles { get; init; }

    public abstract ImmutableList<TitleModel> OriginalTitles { get; init; }

    public abstract int SequenceNumber { get; init; }
}
