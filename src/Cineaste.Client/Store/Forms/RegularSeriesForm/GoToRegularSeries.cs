namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record GoToRegularSeriesAction;

public static class GoToRegularSeriesReducers
{
    [ReducerMethod(typeof(GoToRegularSeriesAction))]
    public static RegularSeriesFormState ReduceGoToRegularSeriesAction(RegularSeriesFormState state) =>
        state with { SelectedSeriesComponent = null };
}
