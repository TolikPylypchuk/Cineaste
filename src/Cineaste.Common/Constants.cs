using System.Text.RegularExpressions;

namespace Cineaste.Common;

public static partial class Constants
{
    public const string SeasonTitleNumberPlaceholder = "#";

    public const int FirstSequenceNumber = 1;
    public const int MinYear = 1900;

    public const int MaxNameLength = 100;
    public const int MaxExternalIdLength = 50;

    public const int ColorLength = 7;
    public const string ColorHexRegexPattern = "^#[0-9A-Fa-f]{6}$";

    public const decimal MinRatingValue = 0.0M;
    public const decimal MaxRatingValue = 10.0M;

    public static readonly Regex ColorHexRegex = GenerateColorHexRegex();
    public static readonly Regex ImdbIdRegex = GenerateImdbIdRegex();
    public static readonly Regex RottenTomatoesIdRegex = GenerateRottenTomatoesIdRegex();

    [GeneratedRegex("^$|^tt\\d+$", RegexOptions.Compiled)]
    private static partial Regex GenerateImdbIdRegex();

    [GeneratedRegex("^$|^(?:m|tv)/[^\\s]+", RegexOptions.Compiled)]
    private static partial Regex GenerateRottenTomatoesIdRegex();

    [GeneratedRegex(ColorHexRegexPattern, RegexOptions.Compiled)]
    private static partial Regex GenerateColorHexRegex();
}
