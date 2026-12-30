using Cineaste.Shared.Validation.Posters;

namespace Cineaste.Shared.Models.Posters;

public sealed record PosterUrlRequest(string Url) : IValidatable<PosterUrlRequest>
{
    public static IValidator<PosterUrlRequest> Validator { get; } = new PosterUrlRequestValidator();
}
