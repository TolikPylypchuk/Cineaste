namespace Cineaste.Shared.Models.Lists;

public sealed record ListModel(
    Guid Id,
    ListConfigurationModel Config,
    ImmutableList<ListKindModel> MovieKinds,
    ImmutableList<ListKindModel> SeriesKinds) : IIdentifyableModel;
