using Cineaste.Client.Store.Forms.TmdbImport;

namespace Cineaste.Client.Store.Forms.MovieForm;

public static class ImportMovieFromTmdbReducers
{
    [ReducerMethod]
    public static MovieFormState ReduceImportMovieFromTmdbResultAction(
        MovieFormState state,
        ImportMovieFromTmdbResultAction action) =>
        action.Handle(
            onSuccess: movie => state with { Fetch = ApiCall.Success(), Model = movie },
            onFailure: _ => state);
}
