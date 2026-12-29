using System.Diagnostics.CodeAnalysis;

using static Cineaste.Client.Store.Forms.PosterUtils;

namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record SetSeasonPosterAction(Guid RegularSeriesId, Guid PartId, PosterRequest Request);

public sealed record SetSeasonPosterResultAction(Guid PartId, ApiResult<string> Result)
    : ResultAction<string>(Result);

public sealed record RemoveSeasonPosterAction(Guid RegularSeriesId, Guid PartId);

public sealed record RemoveSeasonPosterResultAction(Guid PartId, EmptyApiResult Result) : EmptyResultAction(Result);

public static class SetSeasonPosterReducers
{
    [ReducerMethod(typeof(SetSeasonPosterAction))]
    public static RegularSeriesFormState ReduceSetSeasonPosterAction(RegularSeriesFormState state) =>
        state with { SetPoster = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceSetSeasonPosterResultAction(
        RegularSeriesFormState state,
        SetSeasonPosterResultAction action) =>
        action.Handle(
            onSuccess: posterUrl =>
                state with
                {
                    Model = UpdatePosterUrlForSeason(state.Model, action.PartId, posterUrl),
                    SetPoster = ApiCall.Success()
                },
            onFailure: problem => state with { SetPoster = ApiCall.Failure(problem) });

    [ReducerMethod(typeof(RemoveSeasonPosterAction))]
    public static RegularSeriesFormState ReduceRemoveSeasonPosterAction(RegularSeriesFormState state) =>
        state with { RemovePoster = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceRemoveSeasonPosterResultAction(
        RegularSeriesFormState state,
        RemoveSeasonPosterResultAction action) =>
        action.Handle(
            onSuccess: () =>
                state with
                {
                    Model = UpdatePosterUrlForSeason(state.Model, action.PartId, null),
                    RemovePoster = ApiCall.Success()
                },
            onFailure: problem => state with { RemovePoster = ApiCall.Failure(problem) });

    [return: NotNullIfNotNull(nameof(regularSeries))]
    private static RegularSeriesModel? UpdatePosterUrlForSeason(
        RegularSeriesModel? regularSeries,
        Guid partId,
        string? posterUrl) =>
        regularSeries is not null
            ? regularSeries with
            {
                Seasons = regularSeries.Seasons
                    .Select(season =>
                        season with
                        {
                            Parts = season.Parts
                                .Select(part => part.Id == partId ? part with { PosterUrl = posterUrl } : part)
                                .ToImmutableList()
                        })
                    .ToImmutableList()
            }
            : null;
}

public class SetSeasonPosterEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleSetSeasonPoster(SetSeasonPosterAction action, IDispatcher dispatcher)
    {
        var result = await (action.Request switch
        {
            IBrowserFile file => api.SetSeasonPoster(action.RegularSeriesId, action.PartId, file.ToStreamPart())
                .ToApiResultAsync(GetPosterLocation),
            PosterUrlRequest urlRequest => api.SetSeasonPoster(action.RegularSeriesId, action.PartId, urlRequest)
                .ToApiResultAsync(GetPosterLocation)
        });

        dispatcher.Dispatch(new SetSeasonPosterResultAction(action.PartId, result));
    }

    [EffectMethod]
    public async Task HandleRemoveSeasonPoster(RemoveSeasonPosterAction action, IDispatcher dispatcher)
    {
        var result = await api.RemoveSeasonPoster(action.RegularSeriesId, action.PartId).ToApiResultAsync();
        dispatcher.Dispatch(new RemoveSeasonPosterResultAction(action.PartId, result));
    }
}
