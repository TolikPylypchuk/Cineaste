namespace Cineaste.Client.FormModels;

public sealed class ListKindFormModel : FormModelBase<ListKindRequest, ListKindWithUsageModel>
{
    private const string DefaultColor = "#000000";

    private readonly Func<bool> isFirst;
    private readonly Func<bool> isLast;

    public Guid? Id { get; private set; }
    public string Name { get; set; } = String.Empty;

    public string WatchedColor { get; set; } = String.Empty;
    public string NotWatchedColor { get; set; } = String.Empty;
    public string NotReleasedColor { get; set; } = String.Empty;

    public bool IsUsed { get; private set; }

    public bool IsFirst =>
        this.isFirst();

    public bool IsLast =>
        this.isLast();

    public ListKindFormModel(Func<ListKindFormModel, bool> isFirst, Func<ListKindFormModel, bool> isLast)
    {
        this.isFirst = () => isFirst(this);
        this.isLast = () => isLast(this);

        this.FinishInitialization();
    }

    public override ListKindRequest CreateRequest() =>
        new(
            this.Id,
            this.Name,
            this.WatchedColor,
            this.NotWatchedColor,
            this.NotReleasedColor);

    protected override void CopyFromModel()
    {
        var kind = this.BackingModel;

        this.Id = kind?.Id;
        this.Name = kind?.Name ?? String.Empty;
        this.WatchedColor = kind?.WatchedColor ?? DefaultColor;
        this.NotWatchedColor = kind?.NotWatchedColor ?? DefaultColor;
        this.NotReleasedColor = kind?.NotReleasedColor ?? DefaultColor;
        this.IsUsed = kind?.Used ?? false;
    }
}
