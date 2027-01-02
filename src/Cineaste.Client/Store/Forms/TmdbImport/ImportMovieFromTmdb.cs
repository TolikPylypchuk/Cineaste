using Cineaste.Client.Store.Forms.MovieForm;
using Cineaste.Client.Store.ListPage;

namespace Cineaste.Client.Store.Forms.TmdbImport;

public sealed record ImportMovieFromTmdbAction(TmdbImportRequest Request);

public sealed record ImportMovieFromTmdbResultAction(ApiResult<MovieModel> Result) : ResultAction<MovieModel>(Result);

public static class ImportMovieFromTmdbReducers
{
    [ReducerMethod(typeof(ImportMovieFromTmdbAction))]
    public static ListPageState ReduceImportMovieFromTmdbResultAction(ListPageState state) =>
        state with { ImportFromTmdb = ApiCall.InProgress() };

    [ReducerMethod]
    public static ListPageState ReduceImportMovieFromTmdbResultAction(
        ListPageState state,
        ImportMovieFromTmdbResultAction action) =>
        action.Handle(
            onSuccess: movie =>
                state with
                {
                    ImportFromTmdb = ApiCall.Success(),
                    SelectedItem = movie.ToListItemModel(),
                    SelectionMode = ListPageSelectionMode.Movie
                },
            onFailure: problem => state with { ImportFromTmdb = ApiCall.Failure(problem) });
}

public sealed class ImportMovieFromTmdbActionEffects(IMovieApi api)
{
    [EffectMethod]
    public async Task HandleImportMovieFromTmdbAction(ImportMovieFromTmdbAction action, IDispatcher dispatcher)
    {
        var result = await api.ImportMovieFromTmdb(action.Request).ToApiResultAsync();
        dispatcher.Dispatch(new ImportMovieFromTmdbResultAction(result));
    }
}
