using System.Text.RegularExpressions;

using static Cineaste.Core.Domain.Constants;

namespace Cineaste.Core.Domain;

file static class Constants
{
    public const string Space = " ";
    public const string NumberDelimiter = ":";
}

public sealed partial class ListItem : Entity<ListItem>
{
    private static readonly Regex NumberRegex = CreateNumberRegex();
    private static readonly Regex SpacesOrOtherCharactersRegex = CreateSpacesOrOtherCharactersRegex();

    public CineasteList List { get; private set; }

    public Movie? Movie { get; private set; }
    public RegularSeries? RegularSeries { get; private set; }
    public LimitedSeries? LimitedSeries { get; private set; }
    public Franchise? Franchise { get; private set; }

    public string NormalizedTitle { get; private set; }
    public string NormalizedOriginalTitle { get; private set; }

    public string NormalizedShortTitle { get; private set; }
    public string NormalizedShortOriginalTitle { get; private set; }

    public int? StartYear { get; private set; }
    public int? EndYear { get; private set; }

    public int SequenceNumber { get; set; }

    public Color? ActiveColor { get; set; }

    public bool IsStandalone { get; private set; }
    public bool IsShown { get; private set; }

    [SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "EF Core")]
    private ListItem(Id<ListItem> id)
        : base(id)
    {
        this.List = null!;
        this.NormalizedTitle = String.Empty;
        this.NormalizedOriginalTitle = String.Empty;
        this.NormalizedShortTitle = String.Empty;
        this.NormalizedShortOriginalTitle = String.Empty;
        this.ActiveColor = null;
    }

    public ListItem(Id<ListItem> id, CineasteList list, Movie movie)
        : base(id)
    {
        this.List = list;
        this.Movie = movie;

        this.SetProperties(movie);
        movie.ListItem = this;
    }

    public ListItem(Id<ListItem> id, CineasteList list, RegularSeries regularSeries)
        : base(id)
    {
        this.List = list;
        this.RegularSeries = regularSeries;

        this.SetProperties(regularSeries);
        regularSeries.ListItem = this;
    }

    public ListItem(Id<ListItem> id, CineasteList list, LimitedSeries limitedSeries)
        : base(id)
    {
        this.List = list;
        this.LimitedSeries = limitedSeries;

        this.SetProperties(limitedSeries);
        limitedSeries.ListItem = this;
    }

    public ListItem(Id<ListItem> id, CineasteList list, Franchise franchise)
        : base(id)
    {
        this.List = list;
        this.Franchise = franchise;

        this.SetProperties(franchise);
        franchise.ListItem = this;
    }

    [MemberNotNull(
        nameof(NormalizedShortTitle),
        nameof(NormalizedShortOriginalTitle),
        nameof(NormalizedTitle),
        nameof(NormalizedOriginalTitle))]
    public void SetProperties(Movie movie)
    {
        this.NormalizedShortTitle = this.Normalize(movie.Title.Name);
        this.NormalizedShortOriginalTitle = this.Normalize(movie.OriginalTitle.Name);

        this.NormalizedTitle = this.CreateFullTitle(
            movie.FranchiseItem, this.NormalizedShortTitle, f => f.Title);

        this.NormalizedOriginalTitle = this.CreateFullTitle(
            movie.FranchiseItem, this.NormalizedShortOriginalTitle, f => f.OriginalTitle);

        this.StartYear = movie.Year;
        this.EndYear = movie.Year;

        this.ActiveColor = movie.ActiveColor;

        this.IsStandalone = movie.FranchiseItem is null;
        this.IsShown = true;
    }

    [MemberNotNull(
        nameof(NormalizedShortTitle),
        nameof(NormalizedShortOriginalTitle),
        nameof(NormalizedTitle),
        nameof(NormalizedOriginalTitle))]
    public void SetProperties(RegularSeries regularSeries)
    {
        this.NormalizedShortTitle = this.Normalize(regularSeries.Title.Name);
        this.NormalizedShortOriginalTitle = this.Normalize(regularSeries.OriginalTitle.Name);

        this.NormalizedTitle = this.CreateFullTitle(
            regularSeries.FranchiseItem, this.NormalizedShortTitle, f => f.Title);

        this.NormalizedOriginalTitle = this.CreateFullTitle(
            regularSeries.FranchiseItem, this.NormalizedShortOriginalTitle, f => f.OriginalTitle);

        this.StartYear = regularSeries.StartYear;
        this.EndYear = regularSeries.EndYear;

        this.ActiveColor = regularSeries.ActiveColor;

        this.IsStandalone = regularSeries.FranchiseItem is null;
        this.IsShown = true;
    }

    [MemberNotNull(
        nameof(NormalizedShortTitle),
        nameof(NormalizedShortOriginalTitle),
        nameof(NormalizedTitle),
        nameof(NormalizedOriginalTitle))]
    public void SetProperties(LimitedSeries series)
    {
        this.NormalizedShortTitle = this.Normalize(series.Title.Name);
        this.NormalizedShortOriginalTitle = this.Normalize(series.OriginalTitle.Name);

        this.NormalizedTitle = this.CreateFullTitle(
            series.FranchiseItem, this.NormalizedShortTitle, f => f.Title);

        this.NormalizedOriginalTitle = this.CreateFullTitle(
            series.FranchiseItem, this.NormalizedShortOriginalTitle, f => f.OriginalTitle);

        this.StartYear = series.Period.StartYear;
        this.EndYear = series.Period.EndYear;

        this.ActiveColor = series.ActiveColor;

        this.IsStandalone = series.FranchiseItem is null;
        this.IsShown = true;
    }

    [MemberNotNull(
        nameof(NormalizedShortTitle),
        nameof(NormalizedShortOriginalTitle),
        nameof(NormalizedTitle),
        nameof(NormalizedOriginalTitle))]
    public void SetProperties(Franchise franchise)
    {
        this.NormalizedShortTitle = this.Normalize(franchise.Title.Name);
        this.NormalizedShortOriginalTitle = this.Normalize(franchise.OriginalTitle.Name);

        this.NormalizedTitle = this.CreateFullTitle(
            franchise.FranchiseItem, this.NormalizedShortTitle, f => f.Title);

        this.NormalizedOriginalTitle = this.CreateFullTitle(
            franchise.FranchiseItem, this.NormalizedShortOriginalTitle, f => f.OriginalTitle);

        this.StartYear = franchise.StartYear;
        this.EndYear = franchise.EndYear;

        this.ActiveColor = franchise.ActiveColor;

        this.IsStandalone = franchise.FranchiseItem is null;
        this.IsShown = franchise.ShowTitles;
    }

    public void ReplaceSeriesWithLimitedSeries(LimitedSeries limitedSeries)
    {
        ArgumentNullException.ThrowIfNull(limitedSeries);

        if (this.RegularSeries is null)
        {
            throw new InvalidOperationException("List item is not related to a series");
        }

        this.RegularSeries = null;
        this.LimitedSeries = limitedSeries;
        this.SetProperties(limitedSeries);
        limitedSeries.ListItem = this;
    }

    public void ReplaceLimitedSeriesWithSeries(RegularSeries series)
    {
        ArgumentNullException.ThrowIfNull(series);

        if (this.LimitedSeries is null)
        {
            throw new InvalidOperationException("List item is not related to a limited series");
        }

        this.LimitedSeries = null;
        this.RegularSeries = series;
        this.SetProperties(series);
        series.ListItem = this;
    }

    [GeneratedRegex("([0-9]+)", RegexOptions.Compiled)]
    private static partial Regex CreateNumberRegex();

    [GeneratedRegex("\\s+|\\p{C}+", RegexOptions.Compiled)]
    private static partial Regex CreateSpacesOrOtherCharactersRegex();

    private string CreateFullTitle(FranchiseItem? item, string title, Func<Franchise, Title> franchiseTitle) =>
        item is null
            ? title
            : this.CreateFullTitle(
                item.ParentFranchise.FranchiseItem,
                $"{this.Normalize(franchiseTitle(item.ParentFranchise).Name)}/" +
                $"{this.DelimitNumber(item.SequenceNumber)}/" +
                $"{title}",
                franchiseTitle);

    private string Normalize(string? str)
    {
        if (String.IsNullOrEmpty(str))
        {
            return String.Empty;
        }

        str = str.ToLower(this.List.Configuration.Culture);
        str = this.RemoveSpecialCharacters(str);

        return NumberRegex.Split(str)
            .Select(this.DelimitIfNumber)
            .Aggregate(String.Empty, (acc, item) => acc + item);
    }

    private string RemoveSpecialCharacters(string str)
    {
        str = str
            .Replace(":", Space)
            .Replace(";", Space)
            .Replace("!", Space)
            .Replace("?", Space)
            .Replace("¡", Space)
            .Replace("¿", Space)
            .Replace(".", Space)
            .Replace(",", Space)
            .Replace("-", Space)
            .Replace("–", Space)
            .Replace("—", Space)
            .Replace("_", Space)
            .Replace("*", Space)
            .Replace("+", Space)
            .Replace("=", Space)
            .Replace("#", Space)
            .Replace("$", Space)
            .Replace("%", Space)
            .Replace("&", Space)
            .Replace("'", Space)
            .Replace("’", Space)
            .Replace("`", Space)
            .Replace("\"", Space)
            .Replace("/", Space)
            .Replace("\\", Space)
            .Replace("(", Space)
            .Replace(")", Space)
            .Trim();

        return SpacesOrOtherCharactersRegex.Replace(str, Space);
    }

    private string DelimitIfNumber(string str) =>
        Int32.TryParse(str, out int result) ? this.DelimitNumber(result) : str;

    private string DelimitNumber(int num) =>
        $"{NumberDelimiter}{num}{NumberDelimiter}";
}
