namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record UpdateRegularSeriesAction(Guid Id, RegularSeriesRequest Request);

public sealed record UpdateRegularSeriesResultAction(ApiResult<RegularSeriesModel> Result)
    : ResultAction<RegularSeriesModel>(Result);

public static class UpdateRegularSeriesReducers
{
    [ReducerMethod(typeof(UpdateRegularSeriesAction))]
    public static RegularSeriesFormState ReduceUpdateRegularSeriesAction(RegularSeriesFormState state) =>
        state with { Update = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceUpdateRegularSeriesResultAction(
        RegularSeriesFormState state,
        UpdateRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series => state with { Update = ApiCall.Success(), Model = series },
            onFailure: problem => state with { Update = ApiCall.Failure(problem) });
}

public sealed class UpdateRegularSeriesEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleUpdateRegularSeries(UpdateRegularSeriesAction action, IDispatcher dispatcher)
    {
        var result = await api.UpdateRegularSeries(action.Id, action.Request).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateRegularSeriesResultAction(result));
    }
}
