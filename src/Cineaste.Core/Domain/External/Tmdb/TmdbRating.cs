namespace Cineaste.Core.Domain.External.Tmdb;

public readonly record struct TmdbRating
{
    public decimal Value { get; }

    public TmdbRating(decimal value) =>
        this.Value = value >= MinRatingValue && value <= MaxRatingValue
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));

    [return: NotNullIfNotNull(nameof(value))]
    public static TmdbRating? Nullable(decimal? value) =>
        value.HasValue ? new(value.Value) : null;
}
