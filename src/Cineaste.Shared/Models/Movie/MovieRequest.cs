using Cineaste.Shared.Validation.Movie;

namespace Cineaste.Shared.Models.Movie;

public sealed record MovieRequest(
    ImmutableValueList<TitleRequest> Titles,
    ImmutableValueList<TitleRequest> OriginalTitles,
    int Year,
    bool IsWatched,
    bool IsReleased,
    Guid KindId,
    string? ImdbId,
    long? TmdbId,
    string? RottenTomatoesId,
    Guid? ParentFranchiseId) : IValidatable<MovieRequest>, ITitledRequest
{
    public static IValidator<MovieRequest> Validator { get; } = new MovieRequestValidator();
}
