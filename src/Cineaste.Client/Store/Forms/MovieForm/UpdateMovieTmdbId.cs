namespace Cineaste.Client.Store.Forms.MovieForm;

public sealed record UpdateMovieTmdbIdAction(Guid Id);

public sealed record UpdateMovieTmdbIdResultAction(ApiResult<MovieModel> Result) : ResultAction<MovieModel>(Result);

public static class UpdateMovieTmdbIdReducers
{
    [ReducerMethod(typeof(UpdateMovieTmdbIdAction))]
    public static MovieFormState ReduceUpdateMovieTmdbIdAction(MovieFormState state) =>
        state with { UpdateTmdbId = ApiCall.InProgress() };

    [ReducerMethod]
    public static MovieFormState ReduceUpdateMovieTmdbIdResultAction(
        MovieFormState state,
        UpdateMovieTmdbIdResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { UpdateTmdbId = ApiCall.Success(), Model = movie },
            onFailure: problem => state with { UpdateTmdbId = ApiCall.Failure(problem) });
}

public sealed class UpdateMovieTmdbIdEffects(IMovieApi api)
{
    [EffectMethod]
    public async Task HandleUpdateMovieTmdbId(UpdateMovieTmdbIdAction action, IDispatcher dispatcher)
    {
        var result = await api.UpdateMovieTmdbId(action.Id).ToApiResultAsync();
        dispatcher.Dispatch(new UpdateMovieTmdbIdResultAction(result));
    }
}
