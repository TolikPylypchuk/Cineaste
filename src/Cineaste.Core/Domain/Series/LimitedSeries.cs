namespace Cineaste.Core.Domain.Series;

public sealed class LimitedSeries
    : FranchiseItemEntity<LimitedSeries>, IImdbIdentifyable, ITmdbIdentifyable, IRottenTomatoesIdentifyable
{
    private string network;
    private SeriesKind kind;

    private readonly HashSet<TagContainer> tags;

    public ReleasePeriod Period { get; set; }

    public SeriesWatchStatus WatchStatus
    {
        get;
        set => field = Require.ValidEnum(value);
    }

    public SeriesReleaseStatus ReleaseStatus
    {
        get;
        set => field = Require.ValidEnum(value);
    }

    public string Network
    {
        get => this.network;

        [MemberNotNull(nameof(network))]
        set => this.network = Require.NotBlank(value);
    }

    public SeriesKind Kind
    {
        get => this.kind;

        [MemberNotNull(nameof(kind))]
        set => this.kind = Require.NotNull(value);
    }

    public ImdbId? ImdbId { get; set; }

    public TmdbId? TmdbId { get; set; }

    public RottenTomatoesId? RottenTomatoesId { get; set; }

    public RottenTomatoesId? RottenTomatoesSubId { get; set; }

    public ImdbRating? ImdbRating { get; set; }
    public TmdbRating? TmdbRating { get; set; }

    public PosterHash? PosterHash { get; set; }

    public IReadOnlySet<TagContainer> Tags =>
        this.tags;

    public LimitedSeries(
        Id<LimitedSeries> id,
        IEnumerable<Title> titles,
        ReleasePeriod period,
        SeriesWatchStatus watchStatus,
        SeriesReleaseStatus releaseStatus,
        string network,
        SeriesKind kind)
        : base(id, titles)
    {
        this.Period = period;
        this.WatchStatus = watchStatus;
        this.ReleaseStatus = releaseStatus;
        this.Network = network;
        this.Kind = kind;

        this.tags = [];
    }

    [SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "EF Core")]
    private LimitedSeries(Id<LimitedSeries> id)
        : base(id)
    {
        this.network = null!;
        this.kind = null!;
        this.tags = [];
    }

    public void AddTag(Tag tag) =>
        this.tags.Add(new TagContainer { Tag = tag });

    public void RemoveTag(Tag tag) =>
        this.tags.Remove(new TagContainer { Tag = tag });
}
