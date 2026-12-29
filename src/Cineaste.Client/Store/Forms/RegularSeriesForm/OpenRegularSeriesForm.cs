using Cineaste.Client.Store.ListPage;

namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public static class OpenRegularSeriesFormReducers
{
    [ReducerMethod]
    public static RegularSeriesFormState ReduceStartAddingRegularSeriesAction(
        RegularSeriesFormState _, StartAddingRegularSeriesAction action) =>
        new() { InitialParentFranchiseId = action.ParentFranchiseId, Fetch = ApiCall.Success() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceSelectItemAction(
        RegularSeriesFormState state, SelectItemAction action) =>
        action.Item.Type == ListItemType.RegularSeries
            ? new() { Fetch = ApiCall.InProgress() }
            : state;

    [ReducerMethod(typeof(GoToListItemAction))]
    public static RegularSeriesFormState ReduceGoToListItemAction(RegularSeriesFormState _) =>
        new() { Fetch = ApiCall.InProgress() };

    [ReducerMethod(typeof(GoToFranchiseComponentAction))]
    public static RegularSeriesFormState ReduceGoToFranchiseComponentAction(RegularSeriesFormState _) =>
        new() { Fetch = ApiCall.InProgress() };
}

public sealed class OpenRegularSeriesFormEffects
{
    [EffectMethod]
    public Task HandleSelectItem(SelectItemAction action, IDispatcher dispatcher)
    {
        if (action.Item.Type == ListItemType.RegularSeries)
        {
            dispatcher.Dispatch(new FetchRegularSeriesAction(action.Item.Id));
        }

        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task HandleGoToListItemResult(GoToListItemResultAction action, IDispatcher dispatcher)
    {
        action.Handle(
            onSuccess: item =>
            {
                if (item.Type == ListItemType.RegularSeries)
                {
                    dispatcher.Dispatch(new FetchRegularSeriesAction(item.Id));
                }
            },
            onFailure: _ => { });

        return Task.CompletedTask;
    }
}
