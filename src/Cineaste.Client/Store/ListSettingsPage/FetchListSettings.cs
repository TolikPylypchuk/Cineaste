namespace Cineaste.Client.Store.ListSettingsPage;

public sealed record FetchListSettingsAction;

public sealed record FetchListSettingsResultAction(ApiResult<ListModel> Result) : ResultAction<ListModel>(Result);

public static class FetchListSettingsReducers
{
    [ReducerMethod(typeof(FetchListSettingsAction))]
    public static ListSettingsPageState ReduceFetchListSettingsAction(ListSettingsPageState _) =>
        new() { Fetch = ApiCall.InProgress() };

    [ReducerMethod]
    public static ListSettingsPageState ReduceFetchListSettingsResultAction(
        ListSettingsPageState state,
        FetchListSettingsResultAction action) =>
        action.Handle(
            onSuccess: list =>
                state with
                {
                    ListId = list.Id,
                    MovieKinds = list.MovieKinds,
                    SeriesKinds = list.SeriesKinds,
                    ListConfiguration = list.Config,
                    Fetch = ApiCall.Success()
                },
            onFailure: problem => new() { Fetch = ApiCall.Failure(problem) });
}

public sealed class FetchListSettingsEffects(IListApi api)
{
    [EffectMethod(typeof(FetchListSettingsAction))]
    public async Task HandleFetchListSettingsAction(IDispatcher dispatcher)
    {
        var result = await api.GetList().ToApiResultAsync();
        dispatcher.Dispatch(new FetchListSettingsResultAction(result));
    }
}
