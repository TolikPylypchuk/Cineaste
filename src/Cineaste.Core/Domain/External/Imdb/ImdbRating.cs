namespace Cineaste.Core.Domain.External.Imdb;

public readonly record struct ImdbRating
{
    public decimal Value { get; }

    public ImdbRating(decimal value) =>
        this.Value = value >= MinRatingValue && value <= MaxRatingValue
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));

    [return: NotNullIfNotNull(nameof(value))]
    public static ImdbRating? Nullable(decimal? value) =>
        value.HasValue ? new(value.Value) : null;
}
