namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record UpdateRegularSeriesTmdbIdAction(Guid Id);

public sealed record UpdateRegularSeriesTmdbIdResultAction(ApiResult<RegularSeriesModel> Result)
    : ResultAction<RegularSeriesModel>(Result);

public static class UpdateRegularSeriesTmdbIdReducers
{
    [ReducerMethod(typeof(UpdateRegularSeriesTmdbIdAction))]
    public static RegularSeriesFormState ReduceUpdateRegularSeriesTmdbIdAction(RegularSeriesFormState state) =>
        state with { UpdateTmdbId = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceUpdateRegularSeriesTmdbIdResultAction(
        RegularSeriesFormState state,
        UpdateRegularSeriesTmdbIdResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { UpdateTmdbId = ApiCall.Success(), Model = movie },
            onFailure: problem => state with { UpdateTmdbId = ApiCall.Failure(problem) });
}

public sealed class UpdateRegularSeriesTmdbIdEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleUpdateRegularSeriesTmdbId(UpdateRegularSeriesTmdbIdAction action, IDispatcher dispatcher)
    {
        var result = await api.UpdateRegularSeriesTmdbId(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateRegularSeriesTmdbIdResultAction(result));
    }
}
