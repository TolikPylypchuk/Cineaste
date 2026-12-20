namespace Cineaste.Client.Store.ListSettingsPage;

public sealed record UpdateListConfigurationAction(ListConfigurationRequest Request);

public sealed record UpdateListConfigurationResultAction(ApiResult<ListConfigurationModel> Result)
    : ResultAction<ListConfigurationModel>(Result);

public static class UpdateListConfigurationReducers
{
    [ReducerMethod(typeof(UpdateListConfigurationAction))]
    public static ListSettingsPageState ReduceUpdateListConfigurationAction(ListSettingsPageState state) =>
        state with { UpdateConfiguration = ApiCall.InProgress() };

    [ReducerMethod]
    public static ListSettingsPageState ReduceUpdateListConfigurationResultAction(
        ListSettingsPageState state,
        UpdateListConfigurationResultAction action) =>
        action.Handle(
            onSuccess: config =>
                state with
                {
                    ListSettingsModel = state.ListSettingsModel with { Config = config },
                    UpdateConfiguration = ApiCall.Success()
                },
            onFailure: problem => state with { UpdateConfiguration = ApiCall.Failure(problem) });
}

public sealed class UpdateListConfigurationEffects(IListApi api)
{
    [EffectMethod]
    public async Task HandleUpdateListConfigurationAction(
        UpdateListConfigurationAction action,
        IDispatcher dispatcher)
    {
        var result = await api.UpdateListConfiguration(action.Request).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateListConfigurationResultAction(result));
    }
}
