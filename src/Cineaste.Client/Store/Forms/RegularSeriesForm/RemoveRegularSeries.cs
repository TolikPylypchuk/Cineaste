namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public record RemoveRegularSeriesAction(Guid Id);

public record RemoveRegularSeriesResultAction(Guid Id, EmptyApiResult Result) : EmptyResultAction(Result);

public static class RemoveRegularSeriesReducers
{
    [ReducerMethod(typeof(RemoveRegularSeriesAction))]
    public static RegularSeriesFormState ReduceRemoveRegularSeriesAction(RegularSeriesFormState state) =>
        state with { Remove = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceRemoveRegularSeriesResultAction(
        RegularSeriesFormState state,
        RemoveRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: () => new RegularSeriesFormState(),
            onFailure: problem => state with { Remove = ApiCall.Failure(problem) });
}

public sealed class RemoveRegularSeriesEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleRemoveRegularSeriesAction(RemoveRegularSeriesAction action, IDispatcher dispatcher)
    {
        var result = await api.RemoveRegularSeries(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new RemoveRegularSeriesResultAction(action.Id, result));
    }
}
