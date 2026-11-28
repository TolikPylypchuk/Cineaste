using Cineaste.Client.Store.ListSettingsPage;

namespace Cineaste.Client.Components.ListSettings;

public partial class ListConfigurationForm
{
    private bool IsSaving =>
        this.State.Value.UpdateConfiguration.IsInProgress;

    protected override void OnInitialized()
    {
        this.SubsribeToSuccessfulResult<FetchListSettingsResultAction>(this.SetPropertyValues);
        this.SubsribeToSuccessfulResult<UpdateListConfigurationResultAction>(this.SetPropertyValues);

        this.InitializeFormModel();
        base.OnInitialized();
    }

    private void InitializeFormModel()
    {
        this.FormModel = new();
        this.SetPropertyValues();
    }

    private void Save() =>
        this.WithValidation(request =>
            this.Dispatcher.Dispatch(new UpdateListConfigurationAction(request)));

    private void Cancel()
    {
        this.SetPropertyValues();
        this.ClearValidation();
    }

    private void SetPropertyValues() =>
        this.FormModel.CopyFrom(this.State.Value.ListConfiguration);
}
