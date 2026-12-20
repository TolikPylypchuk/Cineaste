namespace Cineaste.Client.Store.ListSettingsPage;

[FeatureState]
public record class ListSettingsPageState
{
    public ListSettingsModel ListSettingsModel { get; init; } = null!;

    public ImmutableList<SimpleCultureModel> AllCultures { get; init; } = [];

    public ApiCall Fetch { get; init; } = ApiCall.NotStarted();
    public ApiCall FetchCultures { get; init; } = ApiCall.NotStarted();
    public ApiCall UpdateConfiguration { get; init; } = ApiCall.NotStarted();
    public ApiCall UpdateMovieKinds { get; init; } = ApiCall.NotStarted();
    public ApiCall UpdateSeriesKinds { get; init; } = ApiCall.NotStarted();
}
