namespace Cineaste.Shared.Models.List;

public sealed record ListSettingsModel(
    Guid Id,
    ListConfigurationModel Config,
    ImmutableList<ListKindWithUsageModel> MovieKinds,
    ImmutableList<ListKindWithUsageModel> SeriesKinds) : IIdentifyableModel;
