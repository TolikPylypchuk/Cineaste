namespace Cineaste.Shared.Models.Movie;

public sealed record MovieModel(
    Guid Id,
    ImmutableList<TitleModel> Titles,
    ImmutableList<TitleModel> OriginalTitles,
    int Year,
    bool IsWatched,
    bool IsReleased,
    ListKindModel Kind,
    string? ImdbId,
    long? TmdbId,
    string? RottenTomatoesId,
    string ListItemColor,
    int ListSequenceNumber,
    string? PosterUrl,
    FranchiseItemInfoModel? FranchiseItem) : IIdentifyableModel, ITitledModel;
