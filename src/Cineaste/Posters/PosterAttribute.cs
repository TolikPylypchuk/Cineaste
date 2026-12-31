using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;

namespace Cineaste.Posters;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class PosterAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        value is null || this.IsValidPosterContentType(value)
            ? ValidationResult.Success
            : this.ErrorResult(context);

    private bool IsValidPosterContentType(object? value) =>
        value is IFormFile file &&
            MediaTypeHeaderValue.TryParse(file.ContentType, out var parsed) &&
            PosterContentTypes.AcceptedImageContentTypes.Contains(parsed.MediaType, StringComparer.OrdinalIgnoreCase);

    private ValidationResult ErrorResult(ValidationContext context) =>
        new(
            $"Allowed content types: {String.Join(", ", PosterContentTypes.AcceptedImageContentTypes)}",
            context.MemberName is { } memberName ? new[] { memberName } : null);
}
