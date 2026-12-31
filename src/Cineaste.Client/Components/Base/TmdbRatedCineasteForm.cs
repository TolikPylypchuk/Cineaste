using Cineaste.Client.Store.ListPage;

namespace Cineaste.Client.Components.Base;

public abstract class TmdbRatedCineasteForm<TFormModel, TRequest, TModel, TState>
    : PosterCineasteForm<TFormModel, TRequest, TModel, TState>
    where TFormModel : FormModelBase<TRequest, TModel>
    where TRequest : IValidatable<TRequest>
    where TModel : IIdentifyableModel
{

    [Inject]
    public required IState<ListPageState> ListPageState { get; init; }

    protected abstract decimal? TmdbRating { get; }

    protected string FormattedTmdbRating =>
        this.TmdbRating?.ToString("0.0#") ?? this.Loc["TmdbRating.NotAvailable"];

    protected string TmdbRatingColor =>
        this.GetRatingColor(this.TmdbRating);

    protected string GetRatingColor(decimal? rating) =>
        rating switch
        {
            >= 8 => "--rating-color-8-to-10",
            >= 6 and < 8 => "--rating-color-6-to-8",
            >= 4 and < 6 => "--rating-color-4-to-6",
            >= 2 and < 4 => "--rating-color-2-to-4",
            >= 0 and < 2 => "--rating-color-0-to-2",
            _ => "inherit"
        };
}
