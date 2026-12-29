namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record FetchRegularSeriesAction(Guid Id);

public sealed record FetchRegularSeriesResultAction(ApiResult<RegularSeriesModel> Result)
    : ResultAction<RegularSeriesModel>(Result);

public static class FetchRegularSeriesReducers
{
    [ReducerMethod(typeof(FetchRegularSeriesAction))]
    public static RegularSeriesFormState ReduceFetchRegularSeriesAction(RegularSeriesFormState _) =>
        new() { Fetch = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceFetchRegularSeriesResultAction(
        RegularSeriesFormState state,
        FetchRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series =>
                state with { Fetch = ApiCall.Success(), Model = series, SelectedSeriesComponent = null },
            onFailure: problem => state with { Fetch = ApiCall.Failure(problem), SelectedSeriesComponent = null });
}

public sealed partial class FetchRegularSeriesEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleFetchRegularSeries(FetchRegularSeriesAction action, IDispatcher dispatcher)
    {
        var result = await api.GetRegularSeries(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new FetchRegularSeriesResultAction(result));
    }
}
