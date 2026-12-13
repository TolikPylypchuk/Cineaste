namespace Cineaste.Client.Store.ListSettingsPage;

public closed record UpdateListKindsAction(ListKindsRequest Request);

public sealed record UpdateListMovieKindsAction(ListKindsRequest Request) : UpdateListKindsAction(Request);

public sealed record UpdateListSeriesKindsAction(ListKindsRequest Request) : UpdateListKindsAction(Request);

public closed record UpdateListKindsResultAction(ApiResult<DataModel<ListKindModel>> Result)
    : ResultAction<DataModel<ListKindModel>>(Result);

public sealed record UpdateListMovieKindsResultAction(ApiResult<DataModel<ListKindModel>> Result)
    : UpdateListKindsResultAction(Result);

public sealed record UpdateListSeriesKindsResultAction(ApiResult<DataModel<ListKindModel>> Result)
    : UpdateListKindsResultAction(Result);

public static class UpdateListKindsReducers
{
    [ReducerMethod(typeof(UpdateListMovieKindsAction))]
    public static ListSettingsPageState ReduceUpdateListMovieKindsAction(ListSettingsPageState state) =>
        state with { UpdateMovieKinds = ApiCall.InProgress() };

    [ReducerMethod(typeof(UpdateListSeriesKindsAction))]
    public static ListSettingsPageState ReduceUpdateListSeriesKindsAction(ListSettingsPageState state) =>
        state with { UpdateSeriesKinds = ApiCall.InProgress() };

    [ReducerMethod]
    public static ListSettingsPageState ReduceUpdateListMovieKindsResultAction(
        ListSettingsPageState state,
        UpdateListMovieKindsResultAction action) =>
        action.Handle(
            onSuccess: kinds => state with { MovieKinds = kinds.Items, UpdateMovieKinds = ApiCall.Success() },
            onFailure: problem => new() { UpdateMovieKinds = ApiCall.Failure(problem) });

    [ReducerMethod]
    public static ListSettingsPageState ReduceUpdateListSeriesKindsResultAction(
        ListSettingsPageState state,
        UpdateListMovieKindsResultAction action) =>
        action.Handle(
            onSuccess: kinds => state with { SeriesKinds = kinds.Items, UpdateSeriesKinds = ApiCall.Success() },
            onFailure: problem => new() { UpdateSeriesKinds = ApiCall.Failure(problem) });
}

public sealed class UpdateListKindsEffects(IListApi api)
{
    [EffectMethod]
    public async Task HandleUpdateListMovieKindsAction(
        UpdateListMovieKindsAction action,
        IDispatcher dispatcher)
    {
        var result = await api.UpdateListMovieKinds(action.Request).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateListMovieKindsResultAction(result));
    }

    [EffectMethod]
    public async Task HandleUpdateListSeriesKindsAction(
        UpdateListSeriesKindsAction action,
        IDispatcher dispatcher)
    {
        var result = await api.UpdateListSeriesKinds(action.Request).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateListSeriesKindsResultAction(result));
    }
}
