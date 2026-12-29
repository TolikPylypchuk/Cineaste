using Cineaste.Shared.Validation.Series;

namespace Cineaste.Shared.Models.Series;

public sealed record RegularSeriesRequest(
    ImmutableValueList<TitleRequest> Titles,
    ImmutableValueList<TitleRequest> OriginalTitles,
    SeriesWatchStatus WatchStatus,
    SeriesReleaseStatus ReleaseStatus,
    Guid KindId,
    ImmutableValueList<SeasonRequest> Seasons,
    ImmutableValueList<SpecialEpisodeRequest> SpecialEpisodes,
    string? ImdbId,
    int? TmdbId,
    string? RottenTomatoesId,
    Guid? ParentFranchiseId) : IValidatable<RegularSeriesRequest>, ITitledRequest
{
    public static IValidator<RegularSeriesRequest> Validator { get; } = new RegularSeriesRequestValidator();
}
