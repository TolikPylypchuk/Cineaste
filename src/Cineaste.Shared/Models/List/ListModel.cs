namespace Cineaste.Shared.Models.List;

public sealed record ListModel(
    Guid Id,
    ListConfigurationModel Config,
    ImmutableList<ListKindModel> MovieKinds,
    ImmutableList<ListKindModel> SeriesKinds) : IIdentifyableModel;
