namespace Cineaste.Client.FormModels;

public sealed class ListKindFormModel : FormModelBase<ListKindRequest, ListKindModel>
{
    public Guid? Id { get; private set; }
    public string Name { get; set; } = String.Empty;

    public string WatchedColor { get; set; } = String.Empty;
    public string NotWatchedColor { get; set; } = String.Empty;
    public string NotReleasedColor { get; set; } = String.Empty;

    public ListKindFormModel() =>
        this.FinishInitialization();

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
        this.WatchedColor = kind?.WatchedColor ?? String.Empty;
        this.NotWatchedColor = kind?.NotWatchedColor ?? String.Empty;
        this.NotReleasedColor = kind?.NotReleasedColor ?? String.Empty;
    }
}
