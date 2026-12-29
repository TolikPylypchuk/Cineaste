namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record OpenSeriesComponentFormAction(ISeriesComponentFormModel Component);

public static class OpenSeriesComponentFormReducers
{
    [ReducerMethod]
    public static RegularSeriesFormState ReduceOpenSeriesComponentFormAction(
        RegularSeriesFormState state,
        OpenSeriesComponentFormAction action) =>
        state with { SelectedSeriesComponent = action.Component };
}
