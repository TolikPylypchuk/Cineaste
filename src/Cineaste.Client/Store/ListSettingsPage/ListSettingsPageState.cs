namespace Cineaste.Client.Store.ListSettingsPage;

[FeatureState]
public record class ListSettingsPageState
{
    public Guid ListId { get; init; }

    public ListConfigurationModel ListConfiguration { get; init; } = null!;

    public ImmutableList<SimpleCultureModel> AllCultures { get; init; } = [];

    public ImmutableList<ListKindModel> MovieKinds { get; init; } = [];
    public ImmutableList<ListKindModel> SeriesKinds { get; init; } = [];

    public ListModel ListModel =>
        new(this.ListId, this.ListConfiguration, this.MovieKinds, this.SeriesKinds);

    public ApiCall Fetch { get; init; } = ApiCall.NotStarted();
    public ApiCall FetchCultures { get; init; } = ApiCall.NotStarted();
    public ApiCall UpdateConfiguration { get; init; } = ApiCall.NotStarted();
    public ApiCall UpdateMovieKinds { get; init; } = ApiCall.NotStarted();
    public ApiCall UpdateSeriesKinds { get; init; } = ApiCall.NotStarted();
}
