namespace Cineaste.Client.FormModels;

public abstract class SeriesComponentFormModelBase<TRequest, TModel>(RegularSeriesFormModel parentModel)
    : TitledFormModelBase<TRequest, TModel>, ISeriesComponentFormModel
    where TRequest : IValidatable<TRequest>, ITitledRequest
    where TModel : SeriesComponentModel
{
    protected readonly RegularSeriesFormModel parentModel = parentModel;

    public string Title =>
        this.Titles.FirstOrDefault() ?? String.Empty;

    public string Network { get; set; } = String.Empty;

    public abstract string Years { get; }

    public abstract int EndYear { get; }

    public int SequenceNumber { get; set; }

    public bool IsFirst =>
        this.SequenceNumber == FirstSequenceNumber;

    public bool IsLast =>
        this.SequenceNumber == this.parentModel.GetLastSequenceNumber();

    public bool CanSetPoster =>
        this.parentModel.CanComponentSetPoster();

    public int? TmdbId =>
        this.parentModel.TmdbId;

    protected int GetSequenceNumber() =>
        this.parentModel.GetSequenceNumberForComponent(this);
}
