namespace Cineaste.Client.Store.ListSettingsPage;

public sealed record FetchAllCulturesAction;

public sealed record FetchAllCulturesResultAction(ApiResult<ImmutableList<SimpleCultureModel>> Result)
    : ResultAction<ImmutableList<SimpleCultureModel>>(Result);

public static class FetchAllCulturesReducers
{
    [ReducerMethod(typeof(FetchAllCulturesAction))]
    public static ListSettingsPageState ReduceFetchAllCulturesAction(ListSettingsPageState _) =>
        new() { FetchCultures = ApiCall.InProgress() };

    [ReducerMethod]
    public static ListSettingsPageState ReduceFetchAllCulturesResultAction(
        ListSettingsPageState state,
        FetchAllCulturesResultAction action) =>
        action.Handle(
            onSuccess: cultures => state with { AllCultures = cultures, FetchCultures = ApiCall.Success() },
            onFailure: problem => new() { FetchCultures = ApiCall.Failure(problem) });
}

public sealed class FetchAllCulturesEffects(ICultureApi api)
{
    [EffectMethod(typeof(FetchAllCulturesAction))]
    public async Task HandleFetchAllCulturesAction(IDispatcher dispatcher)
    {
        var result = await api.GetAllCultures().ToApiResultAsync();
        dispatcher.Dispatch(new FetchAllCulturesResultAction(result));
    }
}
