namespace Cineaste.Client.Store.Forms.MovieForm;

public sealed record UpdateMovieTmdbRatingAction(Guid Id);

public sealed record UpdateMovieTmdbRatingResultAction(ApiResult<MovieModel> Result) : ResultAction<MovieModel>(Result);

public static class UpdateMovieTmdbRatingReducers
{
    [ReducerMethod(typeof(UpdateMovieTmdbRatingAction))]
    public static MovieFormState ReduceUpdateMovieTmdbRatingAction(MovieFormState state) =>
        state with { UpdateTmdbId = ApiCall.InProgress() };

    [ReducerMethod]
    public static MovieFormState ReduceUpdateMovieTmdbRatingResultAction(
        MovieFormState state,
        UpdateMovieTmdbRatingResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { UpdateTmdbId = ApiCall.Success(), Model = movie },
            onFailure: problem => state with { UpdateTmdbId = ApiCall.Failure(problem) });
}

public sealed class UpdateMovieTmdbRatingEffects(IMovieApi api)
{
    [EffectMethod]
    public async Task HandleUpdateMovieTmdbRating(UpdateMovieTmdbRatingAction action, IDispatcher dispatcher)
    {
        var result = await api.UpdateMovieTmdbRating(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateMovieTmdbRatingResultAction(result));
    }
}
