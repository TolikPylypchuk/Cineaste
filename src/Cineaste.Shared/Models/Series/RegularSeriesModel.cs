using System.Text.Json.Serialization;

namespace Cineaste.Shared.Models.Series;

public sealed record RegularSeriesModel(
    Guid Id,
    ImmutableList<TitleModel> Titles,
    ImmutableList<TitleModel> OriginalTitles,
    SeriesWatchStatus WatchStatus,
    SeriesReleaseStatus ReleaseStatus,
    ListKindModel Kind,
    ImmutableList<SeasonModel> Seasons,
    ImmutableList<SpecialEpisodeModel> SpecialEpisodes,
    string? ImdbId,
    int? TmdbId,
    string? RottenTomatoesId,
    decimal? ImdbRating,
    decimal? TmdbRating,
    string ListItemColor,
    int ListSequenceNumber,
    string? PosterUrl,
    FranchiseItemInfoModel? FranchiseItem) : IIdentifyableModel, ITitledModel
{
    [JsonIgnore]
    public ImmutableList<SeriesComponentModel> Components =>
        this.Seasons.Cast<SeriesComponentModel>()
            .Concat(this.SpecialEpisodes.Cast<SeriesComponentModel>())
            .OrderBy(component => component.SequenceNumber)
            .ToImmutableList();

    [JsonIgnore]
    public int StartYear =>
        this.Seasons
            .Select(season => season.Parts.Min(part => part.Period.StartYear))
            .Concat(this.SpecialEpisodes.Select(episode => episode.Year))
            .Min();

    [JsonIgnore]
    public int EndYear =>
        this.Seasons
            .Select(season => season.Parts.Max(part => part.Period.EndYear))
            .Concat(this.SpecialEpisodes.Select(episode => episode.Year))
            .Max();
}
