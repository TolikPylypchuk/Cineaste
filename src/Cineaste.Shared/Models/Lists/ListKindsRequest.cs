using Cineaste.Shared.Validation.Lists;

namespace Cineaste.Shared.Models.Lists;

public sealed record ListKindsRequest(ImmutableValueList<ListKindRequest> Kinds) : IValidatable<ListKindsRequest>
{
    public static IValidator<ListKindsRequest> Validator { get; } = new ListKindsRequestValidator();
}

public sealed record ListKindRequest(
    Guid? Id,
    string Name,
    string WatchedColor,
    string NotWatchedColor,
    string NotReleasedColor) : IValidatable<ListKindRequest>
{
    public static IValidator<ListKindRequest> Validator { get; } = new ListKindRequestValidator();
}
