using Cineaste.Shared.Models.External;

namespace Cineaste.Shared.Validation.External;

public sealed class TmdbImportRequestValidatorTests
{
    private readonly TmdbImportRequestValidator validator = new();

    [Property(DisplayName = "Validator should validate that TMDB ID is positive")]
    public void ValidatorShouldValidateTmdbIdPositive(int tmdbId)
    {
        var result = validator.TestValidate(new TmdbImportRequest(tmdbId, Guid.NewGuid(), null));

        if (tmdbId > 0)
        {
            result.ShouldNotHaveAnyValidationErrors();
        } else
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("TmdbImport.TmdbId.Invalid");
        }
    }
}
