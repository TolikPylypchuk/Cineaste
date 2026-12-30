namespace Cineaste.Shared.Models.Lists;

public sealed record ListSettingsModel(
    Guid Id,
    ListConfigurationModel Config,
    ImmutableList<ListKindWithUsageModel> MovieKinds,
    ImmutableList<ListKindWithUsageModel> SeriesKinds) : IIdentifyableModel;
