using static Cineaste.Client.Store.Forms.PosterUtils;

namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record SetRegularSeriesPosterAction(Guid RegularSeriesId, PosterRequest Request);

public sealed record SetRegularSeriesPosterResultAction(ApiResult<string> Result) : ResultAction<string>(Result);

public sealed record RemoveRegularSeriesPosterAction(Guid RegularSeriesId);

public sealed record RemoveRegularSeriesPosterResultAction(EmptyApiResult Result) : EmptyResultAction(Result);

public static class SetRegularSeriesPosterReducers
{
    [ReducerMethod(typeof(SetRegularSeriesPosterAction))]
    public static RegularSeriesFormState ReduceSetRegularSeriesPosterAction(RegularSeriesFormState state) =>
        state with { SetPoster = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceSetRegularSeriesPosterResultAction(
        RegularSeriesFormState state,
        SetRegularSeriesPosterResultAction action) =>
        action.Handle(
            onSuccess: posterUrl =>
                state with
                {
                    Model = state.Model is not null ? state.Model with { PosterUrl = posterUrl } : null,
                    SetPoster = ApiCall.Success()
                },
            onFailure: problem => state with { SetPoster = ApiCall.Failure(problem) });

    [ReducerMethod(typeof(RemoveRegularSeriesPosterAction))]
    public static RegularSeriesFormState ReduceRemoveRegularSeriesPosterAction(RegularSeriesFormState state) =>
        state with { RemovePoster = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceRemoveRegularSeriesPosterResultAction(
        RegularSeriesFormState state,
        RemoveRegularSeriesPosterResultAction action) =>
        action.Handle(
            onSuccess: () =>
                state with
                {
                    Model = state.Model is not null ? state.Model with { PosterUrl = null } : null,
                    RemovePoster = ApiCall.Success()
                },
            onFailure: problem => state with { RemovePoster = ApiCall.Failure(problem) });
}

public class SetRegularSeriesPosterEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleSetRegularSeriesPoster(SetRegularSeriesPosterAction action, IDispatcher dispatcher)
    {
        var result = await (action.Request switch
        {
            IBrowserFile file => api.SetRegularSeriesPoster(action.RegularSeriesId, file.ToStreamPart())
                .ToApiResultAsync(GetPosterLocation),
            PosterUrlRequest urlRequest => api.SetRegularSeriesPoster(action.RegularSeriesId, urlRequest)
                .ToApiResultAsync(GetPosterLocation)
        });

        dispatcher.Dispatch(new SetRegularSeriesPosterResultAction(result));
    }

    [EffectMethod]
    public async Task HandleRemoveRegularSeriesPoster(RemoveRegularSeriesPosterAction action, IDispatcher dispatcher)
    {
        var result = await api.RemoveRegularSeriesPoster(action.RegularSeriesId).ToApiResultAsync();
        dispatcher.Dispatch(new RemoveRegularSeriesPosterResultAction(result));
    }
}
