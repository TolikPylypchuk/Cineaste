using Cineaste.Client.Store.Forms;
using Cineaste.Client.Store.Forms.RegularSeriesForm;
using Cineaste.Client.Store.ListPage;

namespace Cineaste.Client.Components.Forms;

public partial class RegularSeriesMainForm
{
    [Parameter]
    public ListItemModel? ListItem { get; set; }

    [Parameter]
    public required override RegularSeriesFormModel FormModel { get; set; }

    [Parameter]
    public required ListConfigurationModel ListConfiguration { get; set; }

    [Parameter]
    public required ImmutableList<ListKindModel> AvailableKinds { get; set; }

    [Parameter]
    public string FormTitle { get; set; } = String.Empty;

    [Parameter]
    public EventCallback FormTitleUpdated { get; set; }

    [Parameter]
    public EventCallback<RegularSeriesRequest> Save { get; set; }

    [Parameter]
    public EventCallback Cancel { get; set; }

    public required MudDataGrid<ISeriesComponentFormModel> ComponentGrid { get; set; }

    protected override decimal? ImdbRating =>
        this.State.Value.Model?.ImdbRating;

    protected override decimal? TmdbRating =>
        this.State.Value.Model?.TmdbRating;

    private ImmutableArray<SeriesWatchStatus> AllWatchStatuses { get; } =
        Enum.GetValues<SeriesWatchStatus>().ToImmutableArray();

    private ImmutableArray<SeriesReleaseStatus> AllReleaseStatuses { get; } =
        Enum.GetValues<SeriesReleaseStatus>().ToImmutableArray();

    private bool IsSaving =>
        this.State.Value.Add.IsInProgress || this.State.Value.Update.IsInProgress;

    private object StatusErrorTrigger =>
        new { this.FormModel.WatchStatus, this.FormModel.ReleaseStatus };

    private bool CanConvertToLimitedSeries =>
        !this.FormModel.HasChanges && !this.FormModel.IsNew && this.FormModel.Components is [SeasonFormModel];

    protected override void OnInitialized()
    {
        this.SubscribeToAction<GoToRegularSeriesAction>(async _ =>
        {
            await this.ComponentGrid.SetSelectedItemAsync(null!);
            this.StateHasChanged();
        });

        this.SubsribeToSuccessfulResult<UpdateRegularSeriesTmdbRatingResultAction>(this.UpdateFormModel);
        this.SubsribeToSuccessfulResult<SetRegularSeriesPosterResultAction>(this.OnPosterUpdated);
        this.SubsribeToSuccessfulResult<RemoveRegularSeriesPosterResultAction>(this.OnPosterUpdated);

        base.OnInitialized();
    }

    protected override object? CreateSetPosterAction(Guid _, PosterRequest request) =>
        this.FormModel.BackingModel is { Id: var id } ? new SetRegularSeriesPosterAction(id, request) : null;

    protected override object? CreateRemovePosterAction(Guid _) =>
        this.FormModel.BackingModel is { Id: var id } ? new RemoveRegularSeriesPosterAction(id) : null;

    protected override void UpdateFormModel() =>
        this.FormModel.CopyFrom(this.State.Value.Model);

    private void FetchRegularSeries()
    {
        if (this.ListItem is not null)
        {
            this.Dispatcher.Dispatch(new FetchRegularSeriesAction(this.ListItem.Id));
        }
    }

    private void AddSeason()
    {
        var season = this.FormModel.AddSeason();
        this.OpenSeriesComponentForm(season);
    }

    private void AddSpecialEpisode()
    {
        var episode = this.FormModel.AddSpecialEpisode();
        this.OpenSeriesComponentForm(episode);
    }

    private bool CanMoveUp(ISeriesComponentFormModel component) =>
        component.SequenceNumber != FirstSequenceNumber;

    private void MoveUp(ISeriesComponentFormModel component) =>
        this.FormModel.MoveComponentUp(component);

    private bool CanMoveDown(ISeriesComponentFormModel component) =>
        component.SequenceNumber != this.FormModel.Components.Count;

    private void MoveDown(ISeriesComponentFormModel component) =>
        this.FormModel.MoveComponentDown(component);

    private void OpenSeriesComponentForm(ISeriesComponentFormModel component) =>
        this.Dispatcher.Dispatch(new OpenSeriesComponentFormAction(component));

    private bool HasImdbId() =>
        !String.IsNullOrEmpty(this.FormModel.ImdbId);

    private bool HasTmdbId() =>
        this.FormModel.TmdbId is not null;

    private bool HasRottenTomatoesId() =>
        !String.IsNullOrEmpty(this.FormModel.RottenTomatoesId);

    private void Close() =>
        this.Dispatcher.Dispatch(new CloseItemAction());

    private Task OnSave() =>
        this.WithValidation(this.Save.InvokeAsync);

    private async Task OnCancel()
    {
        this.ClearValidation();
        await this.Cancel.InvokeAsync();

        if (this.State.Value.InitialParentFranchiseId is Guid franchiseId)
        {
            this.Dispatcher.Dispatch(new GoToListItemAction(franchiseId));
        } else if (this.FormModel.IsNew)
        {
            this.Close();
        }
    }

    private void UpdateTmdbRating()
    {
        if (this.ListPageState.Value.IsTmdbAvailable &&
            this.State.Value.Model is { Id: var id } &&
            !this.FormModel.IsNew &&
            !this.FormModel.HasChanges)
        {
            this.Dispatcher.Dispatch(new UpdateRegularSeriesTmdbRatingAction(id));
        }
    }

    private async Task OpenPosterDialog()
    {
        if (this.FormModel.BackingModel is not null)
        {
            await this.OpenPosterDialog(this.FormTitle);
        }
    }

    private async Task RemovePoster() =>
        await this.RemovePoster(
            "RegularSeriesForm.RemovePosterDialog.Title",
            "RegularSeriesForm.RemovePosterDialog.Body");

    private async Task Remove()
    {
        bool? delete = await this.DialogService.ShowMessageBoxAsync(
            title: this.Loc["RegularSeriesForm.RemoveDialog.Title"],
            markupMessage: new MarkupString(this.Loc["RegularSeriesForm.RemoveDialog.Body"]),
            yesText: this.Loc["Confirmation.Confirm"],
            noText: this.Loc["Confirmation.Cancel"]);

        if (delete == true && this.ListItem is { Id: var id })
        {
            this.Dispatcher.Dispatch(new RemoveRegularSeriesAction(id));
        }
    }

    private void StartAddingParentFranchise()
    {
        if (this.FormModel is
            {
                IsNew: false,
                HasChanges: false,
                ParentFranchiseId: null,
                BackingModel:
                {
                    Id: var id,
                    Titles: [var title, ..],
                    OriginalTitles: [var originalTitle, ..],
                    StartYear: int startYear,
                    EndYear: int endYear,
                    ListItemColor: string listItemColor,
                    ListSequenceNumber: int listSequenceNumber
                }
            })
        {
            var action = new StartAddingParentFranchiseAction(
                title,
                originalTitle,
                new FranchiseItemModel(
                    id,
                    FranchiseItemType.RegularSeries,
                    FirstSequenceNumber,
                    FirstSequenceNumber,
                    title.Name,
                    originalTitle.Name,
                    startYear,
                    endYear,
                    listItemColor,
                    listSequenceNumber),
                this.FormModel.Kind,
                FranchiseKindSource.Series);

            this.Dispatcher.Dispatch(action);
        }
    }

    private void GoToParentFranchise()
    {
        if (this.FormModel.ParentFranchiseId is Guid franchiseId)
        {
            this.Dispatcher.Dispatch(new GoToListItemAction(franchiseId));
        }
    }

    private void GoToNextComponent()
    {
        if (this.FormModel.ParentFranchiseId is Guid franchiseId && this.FormModel.SequenceNumber is int num)
        {
            this.Dispatcher.Dispatch(new GoToFranchiseComponentAction(franchiseId, num + 1));
        }
    }

    private void GoToPreviousComponent()
    {
        if (this.FormModel.ParentFranchiseId is Guid franchiseId && this.FormModel.SequenceNumber is int num)
        {
            this.Dispatcher.Dispatch(new GoToFranchiseComponentAction(franchiseId, num - 1));
        }
    }

    private void ConvertToLimitedSeries()
    {
        if (this.CanConvertToLimitedSeries)
        {
            this.Dispatcher.Dispatch(new ConvertToLimitedSeriesAction(this.FormModel.BackingModel!.Id));
        }
    }
}
