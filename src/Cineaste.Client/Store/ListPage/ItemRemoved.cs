using Cineaste.Client.Store.Forms.FranchiseForm;
using Cineaste.Client.Store.Forms.LimitedSeriesForm;
using Cineaste.Client.Store.Forms.MovieForm;
using Cineaste.Client.Store.Forms.RegularSeriesForm;

namespace Cineaste.Client.Store.ListPage;

public static class ItemRemovedReducers
{
    [ReducerMethod]
    public static ListPageState ReduceRemoveMovieResultAction(ListPageState state, RemoveMovieResultAction action) =>
        ReduceRemoveResultAction(state, action);

    [ReducerMethod]
    public static ListPageState ReduceRemoveRegularSeriesResultAction(
        ListPageState state,
        RemoveRegularSeriesResultAction action) =>
        ReduceRemoveResultAction(state, action);

    [ReducerMethod]
    public static ListPageState ReduceRemoveLimitedSeriesResultAction(
        ListPageState state,
        RemoveLimitedSeriesResultAction action) =>
        ReduceRemoveResultAction(state, action);

    [ReducerMethod]
    public static ListPageState ReduceRemoveFranchiseResultAction(
        ListPageState state,
        RemoveFranchiseResultAction action) =>
        ReduceRemoveResultAction(state, action);

    private static ListPageState ReduceRemoveResultAction(ListPageState state, EmptyResultAction action) =>
        action.Handle(
            onSuccess: () => state with { SelectedItem = null, SelectionMode = ListPageSelectionMode.None },
            onFailure: _ => state);
}
