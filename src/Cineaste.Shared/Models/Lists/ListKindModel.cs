namespace Cineaste.Shared.Models.Lists;

public record ListKindModel(
    Guid Id,
    string Name,
    string WatchedColor,
    string NotWatchedColor,
    string NotReleasedColor,
    ListKindTarget Target): IIdentifyableModel;

public enum ListKindTarget { Movie, Series }

public sealed record ListKindWithUsageModel(
    Guid Id,
    string Name,
    string WatchedColor,
    string NotWatchedColor,
    string NotReleasedColor,
    ListKindTarget Target,
    bool Used) : ListKindModel(Id, Name, WatchedColor, NotWatchedColor, NotReleasedColor, Target);
