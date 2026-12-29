using Cineaste.Client.Store.Forms.RegularSeriesForm;

namespace Cineaste.Client.Store.Forms.LimitedSeriesForm;

public sealed record ConvertToRegularSeriesAction(Guid LimitedSeriesId);

public sealed record ConvertToRegularSeriesResultAction(ApiResult<RegularSeriesModel> Result)
    : ResultAction<RegularSeriesModel>(Result);

public static class ConvertToRegularSeriesReducers
{
    [ReducerMethod(typeof(ConvertToRegularSeriesAction))]
    public static LimitedSeriesFormState ReduceConvertToRegularSeriesAction(LimitedSeriesFormState state) =>
        state with { Convert = ApiCall.InProgress() };

    [ReducerMethod]
    public static LimitedSeriesFormState ReduceConvertToRegularSeriesResultAction(
        LimitedSeriesFormState state,
        ConvertToRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series => state with { Convert = ApiCall.Success() },
            onFailure: problem => state with { Convert = ApiCall.Failure(problem) });

    [ReducerMethod]
    public static RegularSeriesFormState ReduceConvertToRegularSeriesResultAction(
        RegularSeriesFormState state,
        ConvertToRegularSeriesResultAction action) =>
        action.Handle(
            onSuccess: series => state with { Model = series },
            onFailure: _ => state);
}

public sealed class ConvertToRegularSeriesEffects(ILimitedSeriesApi api)
{
    [EffectMethod]
    public async Task HandleConvertToRegularSeries(ConvertToRegularSeriesAction action, IDispatcher dispatcher)
    {
        var result = await api.ConvertToRegularSeries(action.LimitedSeriesId).ToApiResultAsync();
        dispatcher.Dispatch(new ConvertToRegularSeriesResultAction(result));
    }
}
