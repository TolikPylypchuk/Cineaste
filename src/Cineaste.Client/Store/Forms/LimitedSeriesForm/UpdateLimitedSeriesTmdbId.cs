namespace Cineaste.Client.Store.Forms.LimitedSeriesForm;

public sealed record UpdateLimitedSeriesTmdbIdAction(Guid Id);

public sealed record UpdateLimitedSeriesTmdbIdResultAction(ApiResult<LimitedSeriesModel> Result)
    : ResultAction<LimitedSeriesModel>(Result);

public static class UpdateLimitedSeriesTmdbIdReducers
{
    [ReducerMethod(typeof(UpdateLimitedSeriesTmdbIdAction))]
    public static LimitedSeriesFormState ReduceUpdateLimitedSeriesTmdbIdAction(LimitedSeriesFormState state) =>
        state with { UpdateTmdbId = ApiCall.InProgress() };

    [ReducerMethod]
    public static LimitedSeriesFormState ReduceUpdateLimitedSeriesTmdbIdResultAction(
        LimitedSeriesFormState state,
        UpdateLimitedSeriesTmdbIdResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { UpdateTmdbId = ApiCall.Success(), Model = movie },
            onFailure: problem => state with { UpdateTmdbId = ApiCall.Failure(problem) });
}

public sealed class UpdateLimitedSeriesTmdbIdEffects(ILimitedSeriesApi api)
{
    [EffectMethod]
    public async Task HandleUpdateLimitedSeriesTmdbId(UpdateLimitedSeriesTmdbIdAction action, IDispatcher dispatcher)
    {
        var result = await api.UpdateLimitedSeriesTmdbId(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateLimitedSeriesTmdbIdResultAction(result));
    }
}
