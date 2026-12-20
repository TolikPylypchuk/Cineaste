using Cineaste.Client.Store;
using Cineaste.Client.Store.ListSettingsPage;

namespace Cineaste.Client.Components.ListSettings;

public partial class ListKindsForm<TResultAction>
    where TResultAction : ResultAction
{
    [Parameter]
    public string Title { get; set; } = String.Empty;

    [Parameter]
    public Func<ListSettingsModel, ImmutableList<ListKindWithUsageModel>> GetKinds { get; set; } = null!;

    [Parameter]
    public Func<ListKindsRequest, UpdateListKindsAction> UpdateKindsAction { get; set; } = null!;

    [Parameter]
    public ApiCall ApiCall { get; set; } = null!;

    private bool IsSaving =>
        this.ApiCall.IsInProgress;

    protected override void OnInitialized()
    {
        this.SubsribeToSuccessfulResult<FetchListSettingsResultAction>(this.SetPropertyValues);
        this.SubsribeToSuccessfulResult<TResultAction>(this.SetPropertyValues);

        this.FormModel = new(this.GetKinds);
        this.SetPropertyValues();

        base.OnInitialized();
    }

    private void AddKind() =>
        this.FormModel.AddKind();

    private void Save() =>
        this.WithValidation(request => this.Dispatcher.Dispatch(this.UpdateKindsAction(request)));

    private void Cancel()
    {
        this.SetPropertyValues();
        this.ClearValidation();
    }

    private void SetPropertyValues() =>
        this.FormModel.CopyFrom(this.State.Value.ListSettingsModel);

    private void OnKindMovedPrevious(ListKindFormModel kind) =>
        this.FormModel.MoveKindUp(kind);

    private void OnKindMovedNext(ListKindFormModel kind) =>
        this.FormModel.MoveKindDown(kind);

    private void OnKindRemoved(ListKindFormModel kind) =>
        this.FormModel.RemoveKind(kind);
}
