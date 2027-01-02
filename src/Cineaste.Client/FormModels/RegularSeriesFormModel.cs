using System.ComponentModel;

namespace Cineaste.Client.FormModels;

public sealed class RegularSeriesFormModel : TitledFormModelBase<RegularSeriesRequest, RegularSeriesModel>
{
    private readonly ListKindModel defaultKind;
    private readonly TimeProvider timeProvider;

    private readonly ObservableCollection<ISeriesComponentFormModel> components = [];

    private readonly string defaultSeasonTitle;
    private readonly string defaultSeasonOriginalTitle;

    public SeriesWatchStatus WatchStatus { get; set; }
    public SeriesReleaseStatus ReleaseStatus { get; set; }

    public ListKindModel Kind { get; set; }

    public ReadOnlyObservableCollection<ISeriesComponentFormModel> Components { get; }

    public string ImdbId { get; set; } = String.Empty;
    public int? TmdbId { get; set; }
    public string RottenTomatoesId { get; set; } = String.Empty;

    public Guid? ParentFranchiseId { get; private set; }

    public int? SequenceNumber { get; private set; }

    public bool IsFirst { get; private set; }
    public bool IsLast { get; private set; }

    private int YearForNewComponent =>
        this.components.Count == 0
            ? this.timeProvider.GetUtcNow().Year
            : this.components.Max(component => component.EndYear) + 1;

    public RegularSeriesFormModel(
        ListKindModel kind,
        string defaultSeasonTitle,
        string defaultSeasonOriginalTitle,
        Guid? parentFranchiseId,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(defaultSeasonTitle);
        ArgumentNullException.ThrowIfNull(defaultSeasonOriginalTitle);

        this.defaultKind = kind;
        this.Kind = this.defaultKind;
        this.timeProvider = timeProvider;

        this.Components = new(this.components);
        this.ParentFranchiseId = parentFranchiseId;

        this.defaultSeasonTitle = defaultSeasonTitle;
        this.defaultSeasonOriginalTitle = defaultSeasonOriginalTitle;

        this.FinishInitialization();
    }

    public SeasonFormModel AddSeason()
    {
        string seasonNumber = (this.components.OfType<SeasonFormModel>().Count() + 1).ToString();

        var season = new SeasonFormModel(
            this,
            this.defaultSeasonTitle.Replace(SeasonTitleNumberPlaceholder, seasonNumber),
            this.defaultSeasonOriginalTitle.Replace(SeasonTitleNumberPlaceholder, seasonNumber),
            new DateOnly(this.YearForNewComponent, 1, 1),
            this.components.Count > 0 ? this.components[^1].Network : String.Empty,
            this.timeProvider);

        this.components.Add(season);
        season.PropertyChanged += this.OnComponentUpdated;

        this.UpdateRequest();

        return season;
    }

    public SpecialEpisodeFormModel AddSpecialEpisode()
    {
        var episode = new SpecialEpisodeFormModel(
            this,
            new DateOnly(this.YearForNewComponent, 1, 1),
            this.components.Count > 0 ? this.components[^1].Network : String.Empty);

        this.components.Add(episode);
        episode.PropertyChanged += this.OnComponentUpdated;

        this.UpdateRequest();

        return episode;
    }

    public void RemoveComponent(ISeriesComponentFormModel component)
    {
        this.components.Remove(component);
        component.PropertyChanged -= this.OnComponentUpdated;

        foreach (var c in this.components)
        {
            if (c.SequenceNumber > component.SequenceNumber)
            {
                c.SequenceNumber--;
            }
        }

        this.UpdateRequest();
    }

    public void MoveComponentUp(ISeriesComponentFormModel component)
    {
        if (component.SequenceNumber == 1)
        {
            return;
        }

        int index = component.SequenceNumber - 1;

        var previousComponent = this.components[index - 1];

        previousComponent.SequenceNumber++;
        component.SequenceNumber--;

        this.components[index - 1] = component;
        this.components[index] = previousComponent;

        this.UpdateRequest();
    }

    public void MoveComponentDown(ISeriesComponentFormModel component)
    {
        if (component.SequenceNumber == this.components.Count)
        {
            return;
        }

        int index = component.SequenceNumber - 1;

        var nextComponent = this.components[index + 1];

        nextComponent.SequenceNumber--;
        component.SequenceNumber++;

        this.components[index + 1] = component;
        this.components[index] = nextComponent;

        this.UpdateRequest();
    }

    public override void UpdateRequest()
    {
        base.UpdateRequest();

        foreach (var component in this.components)
        {
            component.UpdateRequest();
        }
    }

    public int GetSequenceNumberForComponent(ISeriesComponentFormModel component) =>
        this.components.Contains(component)
            ? this.components.IndexOf(component) + 1
            : (this.components.Max(c => c.SequenceNumber as int?) ?? 0) + 1;

    public int GetSeasonNumber(SeasonFormModel seasonFormModel) =>
        this.components
            .Where(component => component is SeasonFormModel)
            .Select((component, index) => (Component: component, Index: index))
            .Where(componentAndIndex => componentAndIndex.Component == seasonFormModel)
            .Select(componentAndIndex => componentAndIndex.Index + 1)
            .FirstOrDefault(0);

    public int GetLastSequenceNumber() =>
        this.components.Count;

    public bool CanComponentSetPoster() =>
        !(this.IsNew || this.HasChanges);

    public override RegularSeriesRequest CreateRequest() =>
        new(
            this.ToTitleRequests(this.Titles),
            this.ToTitleRequests(this.OriginalTitles),
            this.WatchStatus,
            this.ReleaseStatus,
            this.Kind.Id,
            this.Components
                .OfType<SeasonFormModel>()
                .Select(season => season.CreateRequest())
                .ToImmutableList()
                .AsValue(),
            this.Components
                .OfType<SpecialEpisodeFormModel>()
                .Select(episode => episode.CreateRequest())
                .ToImmutableList()
                .AsValue(),
            this.ImdbId,
            this.TmdbId,
            this.RottenTomatoesId,
            this.ParentFranchiseId);

    protected override void CopyFromModel()
    {
        var series = this.BackingModel;

        this.CopyTitles(series);

        this.WatchStatus = series?.WatchStatus ?? SeriesWatchStatus.NotWatched;
        this.ReleaseStatus = series?.ReleaseStatus ?? SeriesReleaseStatus.NotStarted;
        this.Kind = series?.Kind ?? this.defaultKind;
        this.ImdbId = series?.ImdbId ?? String.Empty;
        this.TmdbId = series?.TmdbId;
        this.RottenTomatoesId = series?.RottenTomatoesId ?? String.Empty;

        this.components.Clear();

        foreach (var component in series?.Components ?? Enumerable.Empty<SeriesComponentModel>())
        {
            switch (component)
            {
                case SeasonModel season:
                    this.AddSeason().CopyFrom(season);
                    break;
                case SpecialEpisodeModel episode:
                    this.AddSpecialEpisode().CopyFrom(episode);
                    break;
            }
        }

        if (series?.FranchiseItem is { } franchiseItem)
        {
            this.ParentFranchiseId = franchiseItem.ParentFranchiseId;
            this.SequenceNumber = franchiseItem.SequenceNumber;
            this.IsFirst = franchiseItem.IsFirstInFranchise;
            this.IsLast = franchiseItem.IsLastInFranchise;
        }
    }

    private void OnComponentUpdated(object? sender, PropertyChangedEventArgs e) =>
        this.UpdateRequest();
}
