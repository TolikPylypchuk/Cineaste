namespace Cineaste.Core.Domain.External.Imdb;

public readonly record struct ImdbId
{
    public string Value { get; }

    public ImdbId(string value) =>
        this.Value = ImdbIdRegex.IsMatch(Require.NotNull(value))
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));

    [return: NotNullIfNotNull(nameof(value))]
    public static ImdbId? Nullable(string? value) =>
        value is not null ? new(value) : null;
}
