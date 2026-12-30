namespace Cineaste.Client.Store.Forms;

public abstract record SeriesFormState<TModel> : TmdbIdFormState<TModel>
{
    public ApiCall Convert { get; init; } = ApiCall.NotStarted();
}
