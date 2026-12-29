namespace Cineaste.Core.Domain.Series;

public sealed class SpecialEpisode : TitledEntity<SpecialEpisode>, IRottenTomatoesIdentifyable
{
    private string network;

    public Month Month { get; set; }

    public int Year
    {
        get;
        set => field = Require.Positive(value);
    }

    public bool IsWatched { get; set; }
    public bool IsReleased { get; set; }

    public string Network
    {
        get => this.network;

        [MemberNotNull(nameof(network))]
        set => this.network = Require.NotBlank(value);
    }

    public int SequenceNumber
    {
        get;
        set => field = Require.Positive(value);
    }

    public RottenTomatoesId? RottenTomatoesId { get; set; }

    public TmdbSpecialEpisode? TmdbSpecialEpisode { get; set; }

    public TmdbRating? TmdbRating { get; set; }

    public PosterHash? PosterHash { get; set; }

    public SpecialEpisode(
        Id<SpecialEpisode> id,
        IEnumerable<Title> titles,
        Month month,
        int year,
        bool isWatched,
        bool isReleased,
        string network,
        int sequenceNumber)
        : base(id, titles)
    {
        this.Month = month;
        this.Year = year;
        this.IsWatched = isWatched;
        this.IsReleased = isReleased;
        this.Network = network;
        this.SequenceNumber = sequenceNumber;
    }

    [SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "EF Core")]
    private SpecialEpisode(Id<SpecialEpisode> id)
        : base(id) =>
        this.network = null!;
}
