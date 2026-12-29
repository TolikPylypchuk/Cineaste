using Cineaste.Client.Store.Forms.FranchiseForm;
using Cineaste.Client.Store.Forms.LimitedSeriesForm;
using Cineaste.Client.Store.Forms.MovieForm;
using Cineaste.Client.Store.Forms.RegularSeriesForm;

namespace Cineaste.Client.Store.ListPage;

public static class ItemUpdatedReducers
{
    [ReducerMethod]
    public static ListPageState ReduceUpdateMovieResultAction(ListPageState state, UpdateMovieResultAction action) =>
        action.Handle(
            onSuccess: movie =>
                state with
                {
                    SelectedItem = movie.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.Movie
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceUpdateSeriesResultAction(
        ListPageState state,
        UpdateRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series =>
                state with
                {
                    SelectedItem = series.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.RegularSeries
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceUpdateLimitedSeriesResultAction(
        ListPageState state,
        UpdateLimitedSeriesResultAction action) =>
        action.Handle(
            onSuccess: limitedSeries =>
                state with
                {
                    SelectedItem = limitedSeries.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.LimitedSeries
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceUpdateFranchiseResultAction(
        ListPageState state,
        UpdateFranchiseResultAction action) =>
        action.Handle(
            onSuccess: franchise =>
                state with
                {
                    SelectedItem = franchise.ShowTitles ? franchise.ToListItemModel() : null,
                    SelectionMode = ListPageSelectionMode.Franchise
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceConvertToLimitedSeriesResultAction(
        ListPageState state,
        ConvertToLimitedSeriesResultAction action) =>
        action.Handle(
            onSuccess: limitedSeries =>
                state with
                {
                    SelectedItem = limitedSeries.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.LimitedSeries
                },
            onFailure: _ => state);

    [ReducerMethod]
    public static ListPageState ReduceConvertToSeriesResultAction(
        ListPageState state,
        ConvertToRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series =>
                state with
                {
                    SelectedItem = series.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.RegularSeries
                },
            onFailure: _ => state);
}
