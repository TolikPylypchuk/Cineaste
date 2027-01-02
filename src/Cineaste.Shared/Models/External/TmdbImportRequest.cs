using Cineaste.Shared.Validation.External;

namespace Cineaste.Shared.Models.External;

public sealed record TmdbImportRequest(int TmdbId, Guid KindId, Guid? ParentFranchiseId)
    : IValidatable<TmdbImportRequest>
{
    public static IValidator<TmdbImportRequest> Validator { get; } = new TmdbImportRequestValidator();
}
