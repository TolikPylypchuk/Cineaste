using Cineaste.Shared.Models.External;

namespace Cineaste.Shared.Validation.External;

public sealed class TmdbImportRequestValidator : CineasteValidator<TmdbImportRequest>
{
    public TmdbImportRequestValidator()
        : base("TmdbImport")
    {
        this.RuleFor(req => req.TmdbId)
            .Must(id => id > 0)
            .WithErrorCode(this.ErrorCode(req => req.TmdbId, Invalid));
    }
}
