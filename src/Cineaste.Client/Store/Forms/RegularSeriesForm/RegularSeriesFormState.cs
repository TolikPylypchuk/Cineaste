namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

[FeatureState]
public sealed record RegularSeriesFormState : PosterFormState<RegularSeriesModel>
{
    public ISeriesComponentFormModel? SelectedSeriesComponent { get; init; }

    public ApiCall Convert { get; init; } = ApiCall.NotStarted();
}
