namespace Cineaste.Core.Domain.Kinds;

public readonly partial record struct Color
{
    public string HexValue { get; }

    public Color(string hexValue) =>
        this.HexValue = ColorHexRegex.IsMatch(Require.NotNull(hexValue))
            ? hexValue
            : throw new ArgumentOutOfRangeException(nameof(hexValue));

    [return: NotNullIfNotNull(nameof(value))]
    public static Color? Nullable(string? value) =>
        value is not null ? new(value) : null;
}
