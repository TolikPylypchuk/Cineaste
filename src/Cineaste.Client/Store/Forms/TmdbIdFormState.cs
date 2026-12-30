namespace Cineaste.Client.Store.Forms;

public abstract record TmdbIdFormState<TModel> : PosterFormState<TModel>
{
    public ApiCall UpdateTmdbId { get; init; } = ApiCall.NotStarted();
}
