using Cineaste.Shared.Validation.Movies;

namespace Cineaste.Shared.Models.Movies;

public sealed record MovieRequest(
    ImmutableValueList<TitleRequest> Titles,
    ImmutableValueList<TitleRequest> OriginalTitles,
    int Year,
    bool IsWatched,
    bool IsReleased,
    Guid KindId,
    string? ImdbId,
    int? TmdbId,
    string? RottenTomatoesId,
    Guid? ParentFranchiseId) : IValidatable<MovieRequest>, ITitledRequest
{
    public static IValidator<MovieRequest> Validator { get; } = new MovieRequestValidator();
}
