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
            >= 9 => "--rating-color-9-to-10",
            >= 8 and < 9 => "--rating-color-8-to-9",
            >= 7 and < 8 => "--rating-color-7-to-8",
            >= 6 and < 7 => "--rating-color-6-to-7",
            >= 5 and < 6 => "--rating-color-5-to-6",
            >= 4 and < 5 => "--rating-color-4-to-5",
            >= 3 and < 4 => "--rating-color-3-to-4",
            >= 2 and < 3 => "--rating-color-2-to-3",
            >= 1 and < 2 => "--rating-color-1-to-2",
            >= 0 and < 1 => "--rating-color-0-to-1",
            _ => "inherit"
        };
}
