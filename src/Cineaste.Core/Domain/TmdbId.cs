namespace Cineaste.Core.Domain;

public readonly record struct TmdbId
{
    public long Value { get; }

    public TmdbId(long value) =>
        this.Value = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));

    [return: NotNullIfNotNull(nameof(value))]
    public static TmdbId? Nullable(long? value) =>
        value.HasValue ? new(value.Value) : null;
}
