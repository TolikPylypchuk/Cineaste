namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

[FeatureState]
public sealed record RegularSeriesFormState : SeriesFormState<RegularSeriesModel>
{
    public ISeriesComponentFormModel? SelectedSeriesComponent { get; init; }
}
