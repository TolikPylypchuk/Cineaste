using Cineaste.Shared.Validation.Franchises;

namespace Cineaste.Shared.Models.Franchise;

public record FranchiseRequest(
    ImmutableValueList<TitleRequest> Titles,
    ImmutableValueList<TitleRequest> OriginalTitles,
    ImmutableValueList<FranchiseItemRequest> Items,
    Guid KindId,
    FranchiseKindSource KindSource,
    int? TmdbId,
    bool ShowTitles,
    bool IsLooselyConnected,
    bool ContinueNumbering,
    Guid? ParentFranchiseId) : IValidatable<FranchiseRequest>, ITitledRequest
{
    public static IValidator<FranchiseRequest> Validator { get; } = new FranchiseRequestValidator();
}

public record FranchiseItemRequest(
    Guid Id,
    FranchiseItemType Type,
    int SequenceNumber,
    bool ShouldDisplayNumber);
