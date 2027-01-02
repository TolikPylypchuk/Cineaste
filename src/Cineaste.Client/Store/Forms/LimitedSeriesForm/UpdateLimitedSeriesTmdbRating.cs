namespace Cineaste.Client.Store.Forms.LimitedSeriesForm;

public sealed record UpdateLimitedSeriesTmdbRatingAction(Guid Id);

public sealed record UpdateLimitedSeriesTmdbRatingResultAction(ApiResult<LimitedSeriesModel> Result)
    : ResultAction<LimitedSeriesModel>(Result);

public static class UpdateLimitedSeriesTmdbRatingReducers
{
    [ReducerMethod(typeof(UpdateLimitedSeriesTmdbRatingAction))]
    public static LimitedSeriesFormState ReduceUpdateLimitedSeriesTmdbRatingAction(LimitedSeriesFormState state) =>
        state with { UpdateTmdbId = ApiCall.InProgress() };

    [ReducerMethod]
    public static LimitedSeriesFormState ReduceUpdateLimitedSeriesTmdbRatingResultAction(
        LimitedSeriesFormState state,
        UpdateLimitedSeriesTmdbRatingResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { UpdateTmdbId = ApiCall.Success(), Model = movie },
            onFailure: problem => state with { UpdateTmdbId = ApiCall.Failure(problem) });
}

public sealed class UpdateLimitedSeriesTmdbRatingEffects(ILimitedSeriesApi api)
{
    [EffectMethod]
    public async Task HandleUpdateLimitedSeriesTmdbRating(
        UpdateLimitedSeriesTmdbRatingAction action,
        IDispatcher dispatcher)
    {
        var result = await api.UpdateLimitedSeriesTmdbRating(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateLimitedSeriesTmdbRatingResultAction(result));
    }
}
