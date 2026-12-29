namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record AddRegularSeriesAction(RegularSeriesRequest Request);

public sealed record AddRegularSeriesResultAction(ApiResult<RegularSeriesModel> Result)
    : ResultAction<RegularSeriesModel>(Result);

public static class AddRegularSeriesReducers
{
    [ReducerMethod(typeof(AddRegularSeriesAction))]
    public static RegularSeriesFormState ReduceAddRegularSeriesAction(RegularSeriesFormState state) =>
        state with { Add = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceAddRegularSeriesResultAction(
        RegularSeriesFormState state,
        AddRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series => state with
            {
                InitialParentFranchiseId = null,
                Add = ApiCall.Success(),
                Model = series
            },
            onFailure: problem => state with { Add = ApiCall.Failure(problem) });
}

public sealed class AddRegularSeriesEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleAddRegularSeries(AddRegularSeriesAction action, IDispatcher dispatcher)
    {
        var result = await api.AddRegularSeries(action.Request).ToApiResultAsync();
        dispatcher.Dispatch(new AddRegularSeriesResultAction(result));
    }
}
