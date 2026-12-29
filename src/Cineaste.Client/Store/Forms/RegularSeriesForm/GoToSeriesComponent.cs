namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record GoToNextSeriesComponentAction(RegularSeriesFormModel FormModel);

public sealed record GoToPreviousSeriesComponentAction(RegularSeriesFormModel FormModel);

public static class GoToSeriesComponentReducers
{
    [ReducerMethod]
    public static RegularSeriesFormState ReduceGoToNextSeriesComponentAction(
        RegularSeriesFormState state,
        GoToNextSeriesComponentAction action) =>
        state.SelectedSeriesComponent is null
            ? state
            : state with
            {
                SelectedSeriesComponent = action.FormModel.Components
                    .FirstOrDefault(c => c.SequenceNumber == state.SelectedSeriesComponent.SequenceNumber + 1)
            };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceGoToPreviousSeriesComponentAction(
        RegularSeriesFormState state,
        GoToPreviousSeriesComponentAction action) =>
        state.SelectedSeriesComponent is null
            ? state
            : state with
            {
                SelectedSeriesComponent = action.FormModel.Components
                    .FirstOrDefault(c => c.SequenceNumber == state.SelectedSeriesComponent.SequenceNumber - 1)
            };
}
