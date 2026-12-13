using Cineaste.Client.Store.ListSettingsPage;

namespace Cineaste.Client.Store.ListPage;

public sealed class UpdateListKinds
{
    [ReducerMethod]
    public static ListPageState ReduceUpdateListMovieKindsResultAction(
        ListPageState state,
        UpdateListMovieKindsResultAction action) =>
        action.Handle(
            onSuccess: kinds => state with { AvailableMovieKinds = kinds.Items },
            onFailure: problem => state);

    [ReducerMethod]
    public static ListPageState ReduceUpdateListSeriesKindsResultAction(
        ListPageState state,
        UpdateListMovieKindsResultAction action) =>
        action.Handle(
            onSuccess: kinds => state with { AvailableSeriesKinds = kinds.Items },
            onFailure: problem => state);
}
