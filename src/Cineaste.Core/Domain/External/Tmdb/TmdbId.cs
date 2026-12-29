namespace Cineaste.Core.Domain.External.Tmdb;

public readonly record struct TmdbId
{
    public int Value { get; }

    public TmdbId(int value) =>
        this.Value = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));

    [return: NotNullIfNotNull(nameof(value))]
    public static TmdbId? Nullable(int? value) =>
        value.HasValue ? new(value.Value) : null;
}
