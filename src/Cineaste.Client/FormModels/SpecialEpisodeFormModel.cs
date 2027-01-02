namespace Cineaste.Client.FormModels;

public sealed class SpecialEpisodeFormModel : SeriesComponentFormModelBase<SpecialEpisodeRequest, SpecialEpisodeModel>
{
    private readonly DateTime defaultDate;
    private readonly string defaultNetwork;

    public bool IsWatched { get; set; }
    public bool IsReleased { get; set; }

    public DateTime? Date { get; set; }

    public int? TmdbSeasonNumber { get; set; }
    public int? TmdbEpisodeNumber { get; set; }

    public string RottenTomatoesId { get; set; } = String.Empty;

    public int Month =>
        (this.Date ?? this.defaultDate).Month;

    public int Year =>
        (this.Date ?? this.defaultDate).Year;

    public override string Years =>
        this.Date?.Year.ToString() ?? String.Empty;

    public override int EndYear =>
        this.Year;

    public SpecialEpisodeFormModel(RegularSeriesFormModel parentModel, string network, TimeProvider timeProvider)
        : this(parentModel, DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime), network)
    { }

    public SpecialEpisodeFormModel(RegularSeriesFormModel parentModel, DateOnly date, string network)
        : base(parentModel)
    {
        this.defaultDate = date.ToDateTime(TimeOnly.MinValue);

        this.Date = this.defaultDate;
        this.Network = this.defaultNetwork = network;
        this.SequenceNumber = this.GetSequenceNumber();

        this.FinishInitialization();
    }

    public override SpecialEpisodeRequest CreateRequest() =>
        new(
            this.BackingModel?.Id,
            this.ToTitleRequests(this.Titles),
            this.ToTitleRequests(this.OriginalTitles),
            this.SequenceNumber,
            this.IsWatched,
            this.IsReleased,
            this.Network,
            this.Month,
            this.Year,
            this.TmdbSeasonNumber,
            this.TmdbEpisodeNumber,
            this.RottenTomatoesId);

    protected override void CopyFromModel()
    {
        var episode = this.BackingModel;

        this.CopyTitles(episode);

        this.IsWatched = episode?.IsWatched ?? false;
        this.IsReleased = episode?.IsReleased ?? true;

        this.Network = episode?.Network ?? this.defaultNetwork;

        this.Date = episode?.Month is not null && episode?.Year is not null
            ? new DateTime(episode.Year, episode.Month, 1)
            : this.defaultDate;

        this.TmdbSeasonNumber = episode?.TmdbSeasonNumber;
        this.TmdbEpisodeNumber = episode?.TmdbEpisodeNumber;
        this.RottenTomatoesId = episode?.RottenTomatoesId ?? String.Empty;
        this.SequenceNumber = episode?.SequenceNumber ?? this.GetSequenceNumber();
    }
}
