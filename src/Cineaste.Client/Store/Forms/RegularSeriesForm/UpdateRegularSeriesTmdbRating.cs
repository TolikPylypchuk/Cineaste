namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record UpdateRegularSeriesTmdbRatingAction(Guid Id);

public sealed record UpdateRegularSeriesTmdbRatingResultAction(ApiResult<RegularSeriesModel> Result)
    : ResultAction<RegularSeriesModel>(Result);

public static class UpdateRegularSeriesTmdbRatingReducers
{
    [ReducerMethod(typeof(UpdateRegularSeriesTmdbRatingAction))]
    public static RegularSeriesFormState ReduceUpdateRegularSeriesTmdbRatingAction(RegularSeriesFormState state) =>
        state with { UpdateTmdbId = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceUpdateRegularSeriesTmdbRatingResultAction(
        RegularSeriesFormState state,
        UpdateRegularSeriesTmdbRatingResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { UpdateTmdbId = ApiCall.Success(), Model = movie },
            onFailure: problem => state with { UpdateTmdbId = ApiCall.Failure(problem) });
}

public sealed class UpdateRegularSeriesTmdbRatingEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleUpdateRegularSeriesTmdbRating(
        UpdateRegularSeriesTmdbRatingAction action,
        IDispatcher dispatcher)
    {
        var result = await api.UpdateRegularSeriesTmdbRating(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateRegularSeriesTmdbRatingResultAction(result));
    }
}
