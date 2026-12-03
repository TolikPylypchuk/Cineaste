using System.Text.RegularExpressions;

namespace Cineaste.Core.Domain;

public readonly partial record struct Color
{
    public const int Length = 7;
    public const string RegexPattern = "#[0-9A-Fa-f]{6}";

    private static readonly Regex ColorHexRegex = GenerateColorHexRegex();

    public string HexValue { get; }

    public Color(string hexValue) =>
        this.HexValue = ColorHexRegex.IsMatch(Require.NotNull(hexValue))
            ? hexValue
            : throw new ArgumentOutOfRangeException(nameof(hexValue));

    public static Color? Nullable(string? value) =>
        value is not null ? new(value) : null;

    [GeneratedRegex(RegexPattern, RegexOptions.Compiled)]
    private static partial Regex GenerateColorHexRegex();
}
