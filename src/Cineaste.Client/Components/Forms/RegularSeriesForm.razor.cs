using Cineaste.Client.Store.Forms.RegularSeriesForm;

namespace Cineaste.Client.Components.Forms;

public partial class RegularSeriesForm
{
    [Parameter]
    public required ListConfigurationModel ListConfiguration { get; set; }

    [Parameter]
    public required ImmutableList<ListKindModel> AvailableKinds { get; set; }

    [Parameter]
    public ListItemModel? ListItem { get; set; }

    private string FormTitle { get; set; } = String.Empty;

    private RegularSeriesFormModel FormModel { get; set; } = null!;

    protected override void OnInitialized()
    {
        this.SubsribeToSuccessfulResult<FetchRegularSeriesResultAction>(this.SetPropertyValues);
        this.SubsribeToSuccessfulResult<AddRegularSeriesResultAction>(this.OnRegularSeriesCreated);
        this.SubsribeToSuccessfulResult<UpdateRegularSeriesResultAction>(this.OnRegularSeriesUpdated);

        base.OnInitialized();
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        this.InitializeFormModel();
    }

    private void InitializeFormModel()
    {
        if (this.FormModel is not null)
        {
            this.FormModel.TitlesUpdated -= this.OnTitlesUpdated;
            this.FormModel.OriginalTitlesUpdated -= this.OnOriginalTitlesUpdated;
        }

        var config = this.ListConfiguration;
        this.FormModel = new(
            this.AvailableKinds.First(),
            config.DefaultSeasonTitle,
            config.DefaultSeasonOriginalTitle,
            this.State.Value.InitialParentFranchiseId,
            this.TimeProvider);

        this.FormModel.CopyFrom(this.State.Value.Model);

        this.FormModel.TitlesUpdated += this.OnTitlesUpdated;
        this.FormModel.OriginalTitlesUpdated += this.OnOriginalTitlesUpdated;

        this.SetPropertyValues();
    }

    private void SetPropertyValues()
    {
        this.FormModel.CopyFrom(this.State.Value.Model);
        this.UpdateFormTitle();
    }

    private void OnTitlesUpdated(object? sender, EventArgs e) =>
        this.UpdateFormTitle();

    private void OnOriginalTitlesUpdated(object? sender, EventArgs e) =>
        this.StateHasChanged();

    private void UpdateFormTitle() =>
        this.FormTitle = this.FormModel.Titles.FirstOrDefault() ?? String.Empty;

    private void RemoveComponent(ISeriesComponentFormModel component)
    {
        this.FormModel.RemoveComponent(component);
        this.Dispatcher.Dispatch(new GoToRegularSeriesAction());
    }

    private void GoToNextComponent() =>
        this.Dispatcher.Dispatch(new GoToNextSeriesComponentAction(this.FormModel));

    private void GoToPreviousComponent() =>
        this.Dispatcher.Dispatch(new GoToPreviousSeriesComponentAction(this.FormModel));

    private void Save(RegularSeriesRequest request) =>
        this.Dispatcher.Dispatch(this.ListItem is not null
            ? new UpdateRegularSeriesAction(this.ListItem.Id, request)
            : new AddRegularSeriesAction(request));

    private void Cancel() =>
        this.SetPropertyValues();

    private void OnRegularSeriesCreated() =>
        this.SetPropertyValues();

    private void OnRegularSeriesUpdated() =>
        this.SetPropertyValues();
}
