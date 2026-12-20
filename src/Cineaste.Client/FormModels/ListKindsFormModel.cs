using System.ComponentModel;

namespace Cineaste.Client.FormModels;

public sealed class ListKindsFormModel : FormModelBase<ListKindsRequest, ListSettingsModel>
{
    private readonly ObservableCollection<ListKindFormModel> kinds = [];
    private readonly Func<ListSettingsModel, ImmutableList<ListKindWithUsageModel>> getKinds;

    public ReadOnlyObservableCollection<ListKindFormModel> Kinds { get; }

    public ListKindsFormModel(Func<ListSettingsModel, ImmutableList<ListKindWithUsageModel>> getKinds)
    {
        this.Kinds = new(this.kinds);
        this.getKinds = getKinds;

        this.FinishInitialization();
    }

    public ListKindFormModel AddKind()
    {
        var kind = new ListKindFormModel(this.IsFirst, this.IsLast);
        kind.CopyFrom(null);
        kind.PropertyChanged += this.OnKindUpdated;

        this.kinds.Add(kind);
        this.UpdateRequest();

        return kind;
    }

    public void RemoveKind(ListKindFormModel kind)
    {
        this.kinds.Remove(kind);
        kind.PropertyChanged -= this.OnKindUpdated;

        this.UpdateRequest();
    }

    public void MoveKindUp(ListKindFormModel kind)
    {
        int index = this.kinds.IndexOf(kind);
        if (index <= 0)
        {
            return;
        }

        var previousKind = this.kinds[index - 1];
        this.kinds[index - 1] = kind;
        this.kinds[index] = previousKind;

        this.UpdateRequest();
    }

    public void MoveKindDown(ListKindFormModel kind)
    {
        int index = this.kinds.IndexOf(kind);
        if (index == this.kinds.Count - 1 || index < 0)
        {
            return;
        }

        var nextKind = this.kinds[index + 1];
        this.kinds[index + 1] = kind;
        this.kinds[index] = nextKind;

        this.UpdateRequest();
    }

    public override void UpdateRequest()
    {
        base.UpdateRequest();

        foreach (var kind in this.kinds)
        {
            kind.UpdateRequest();
        }
    }

    public override ListKindsRequest CreateRequest() =>
        new(this.kinds.Select(kind => kind.CreateRequest()).ToImmutableList().AsValue());

    protected override void CopyFromModel()
    {
        var listSettingsModel = this.BackingModel;

        foreach (var kind in this.kinds)
        {
            kind.PropertyChanged -= this.OnKindUpdated;
        }

        kinds.Clear();

        if (listSettingsModel is not null)
        {
            foreach (var kindModel in this.getKinds(listSettingsModel))
            {
                var kind = new ListKindFormModel(this.IsFirst, this.IsLast);
                kind.CopyFrom(kindModel);
                kind.PropertyChanged += this.OnKindUpdated;
                kinds.Add(kind);
            }
        }
    }

    private void OnKindUpdated(object? sender, PropertyChangedEventArgs e) =>
        this.OnPropertyChanged(nameof(this.Kinds));

    private bool IsFirst(ListKindFormModel kind) =>
        this.kinds.IndexOf(kind) == 0;

    private bool IsLast(ListKindFormModel kind) =>
        this.kinds.IndexOf(kind) == this.kinds.Count - 1;
}
