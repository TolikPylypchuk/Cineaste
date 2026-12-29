using System.Diagnostics.CodeAnalysis;

using static Cineaste.Client.Store.Forms.PosterUtils;

namespace Cineaste.Client.Store.Forms.RegularSeriesForm;

public sealed record SetSpecialEpisodePosterAction(Guid RegularSeriesId, Guid EpisodeId, PosterRequest Request);

public sealed record SetSpecialEpisodePosterResultAction(Guid EpisodeId, ApiResult<string> Result)
    : ResultAction<string>(Result);

public sealed record RemoveSpecialEpisodePosterAction(Guid RegularSeriesId, Guid EpisodeId);

public sealed record RemoveSpecialEpisodePosterResultAction(Guid EpisodeId, EmptyApiResult Result)
    : EmptyResultAction(Result);

public static class SetSpecialEpisodePosterReducers
{
    [ReducerMethod(typeof(SetSpecialEpisodePosterAction))]
    public static RegularSeriesFormState ReduceSetSpecialEpisodePosterAction(RegularSeriesFormState state) =>
        state with { SetPoster = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceSetSpecialEpisodePosterResultAction(
        RegularSeriesFormState state,
        SetSpecialEpisodePosterResultAction action) =>
        action.Handle(
            onSuccess: posterUrl =>
                state with
                {
                    Model = UpdatePosterUrlForSpecialEpisode(state.Model, action.EpisodeId, posterUrl),
                    SetPoster = ApiCall.Success()
                },
            onFailure: problem => state with { SetPoster = ApiCall.Failure(problem) });

    [ReducerMethod(typeof(RemoveSpecialEpisodePosterAction))]
    public static RegularSeriesFormState ReduceRemoveSpecialEpisodePosterAction(RegularSeriesFormState state) =>
        state with { RemovePoster = ApiCall.InProgress() };

    [ReducerMethod]
    public static RegularSeriesFormState ReduceRemoveSpecialEpisodePosterResultAction(
        RegularSeriesFormState state,
        RemoveSpecialEpisodePosterResultAction action) =>
        action.Handle(
            onSuccess: () =>
                state with
                {
                    Model = UpdatePosterUrlForSpecialEpisode(state.Model, action.EpisodeId, null),
                    RemovePoster = ApiCall.Success()
                },
            onFailure: problem => state with { RemovePoster = ApiCall.Failure(problem) });

    [return: NotNullIfNotNull(nameof(series))]
    private static RegularSeriesModel? UpdatePosterUrlForSpecialEpisode(
        RegularSeriesModel? series,
        Guid episodeId,
        string? posterUrl) =>
        series is not null
            ? series with
            {
                SpecialEpisodes = series.SpecialEpisodes
                    .Select(episode => episode.Id == episodeId ? episode with { PosterUrl = posterUrl } : episode)
                    .ToImmutableList()
            }
            : null;
}

public class SetSpecialEpisodePosterEffects(IRegularSeriesApi api)
{
    [EffectMethod]
    public async Task HandleSetSpecialEpisodePoster(SetSpecialEpisodePosterAction action, IDispatcher dispatcher)
    {
        var result = await (action.Request switch
        {
            IBrowserFile file => api
                .SetSpecialEpisodePoster(action.RegularSeriesId, action.EpisodeId, file.ToStreamPart())
                .ToApiResultAsync(GetPosterLocation),
            PosterUrlRequest urlRequest => api
                .SetSpecialEpisodePoster(action.RegularSeriesId, action.EpisodeId, urlRequest)
                .ToApiResultAsync(GetPosterLocation)
        });

        dispatcher.Dispatch(new SetSpecialEpisodePosterResultAction(action.EpisodeId, result));
    }

    [EffectMethod]
    public async Task HandleRemoveSpecialEpisodePoster(RemoveSpecialEpisodePosterAction action, IDispatcher dispatcher)
    {
        var result = await api.RemoveSpecialEpisodePoster(action.RegularSeriesId, action.EpisodeId).ToApiResultAsync();
        dispatcher.Dispatch(new RemoveSpecialEpisodePosterResultAction(action.EpisodeId, result));
    }
}
