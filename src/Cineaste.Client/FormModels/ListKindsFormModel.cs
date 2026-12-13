using System.ComponentModel;

namespace Cineaste.Client.FormModels;

public sealed class ListKindsFormModel : FormModelBase<ListKindsRequest, ListModel>
{
    private readonly ObservableCollection<ListKindFormModel> kinds = [];
    private readonly Func<ListModel, ImmutableList<ListKindModel>> getKinds;

    public ReadOnlyObservableCollection<ListKindFormModel> Kinds { get; }

    public ListKindsFormModel(Func<ListModel, ImmutableList<ListKindModel>> getKinds)
    {
        this.Kinds = new(this.kinds);
        this.getKinds = getKinds;

        this.FinishInitialization();
    }

    public override ListKindsRequest CreateRequest() =>
        new([.. this.kinds.Select(kind => kind.CreateRequest())]);

    protected override void CopyFromModel()
    {
        var listModel = this.BackingModel;

        foreach (var kind in this.kinds)
        {
            kind.PropertyChanged -= this.OnKindUpdated;
        }

        kinds.Clear();

        if (listModel is not null)
        {
            foreach (var kindModel in this.getKinds(listModel))
            {
                var kind = new ListKindFormModel();
                kind.CopyFrom(kindModel);
                kind.PropertyChanged += this.OnKindUpdated;
                kinds.Add(kind);
            }
        }
    }

    private void OnKindUpdated(object? sender, PropertyChangedEventArgs e) =>
        this.OnPropertyChanged(nameof(this.Kinds));
}
