using Cineaste.Client.Store.Forms.FranchiseForm;
using Cineaste.Client.Store.Forms.LimitedSeriesForm;
using Cineaste.Client.Store.Forms.MovieForm;
using Cineaste.Client.Store.Forms.RegularSeriesForm;

namespace Cineaste.Client.Store.ListPage;

public static class ItemAddedReducers
{
    [ReducerMethod]
    public static ListPageState ReduceAddMovieResultAction(ListPageState state, AddMovieResultAction action) =>
        action.Handle(
            onSuccess: movie =>
                state with
                {
                    SelectedItem = movie.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.Movie
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceAddRegularSeriesResultAction(
        ListPageState state,
        AddRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series =>
                state with
                {
                    SelectedItem = series.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.RegularSeries
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceAddLimitedSeriesResultAction(
        ListPageState state,
        AddLimitedSeriesResultAction action) =>
        action.Handle(
            onSuccess: series =>
                state with
                {
                    SelectedItem = series.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.LimitedSeries
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceAddFranchiseResultAction(ListPageState state, AddFranchiseResultAction action) =>
        action.Handle(
            onSuccess: franchise =>
                state with
                {
                    SelectedItem = franchise.ShowTitles ? franchise.ToListItemModel() : null,
                    SelectionMode = ListPageSelectionMode.Franchise
                },
            onFailure: _ => state);
}
