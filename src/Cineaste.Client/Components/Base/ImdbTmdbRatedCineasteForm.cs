namespace Cineaste.Client.Components.Base;

public abstract class ImdbTmdbRatedCineasteForm<TFormModel, TRequest, TModel, TState>
    : TmdbRatedCineasteForm<TFormModel, TRequest, TModel, TState>
    where TFormModel : FormModelBase<TRequest, TModel>
    where TRequest : IValidatable<TRequest>
    where TModel : IIdentifyableModel
{
    protected abstract decimal? ImdbRating { get; }

    protected string FormattedImdbRating =>
        this.ImdbRating?.ToString("0.0#") ?? this.Loc["ImdbRating.NotAvailable"];

    protected string ImdbRatingColor =>
        this.GetRatingColor(this.ImdbRating);
}
