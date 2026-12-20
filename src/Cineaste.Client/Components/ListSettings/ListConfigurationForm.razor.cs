using System.ComponentModel;

using Cineaste.Client.Store.ListSettingsPage;

namespace Cineaste.Client.Components.ListSettings;

public partial class ListConfigurationForm
{
    private bool IsSaving =>
        this.State.Value.UpdateConfiguration.IsInProgress;

    private ImmutableList<ListSortOrder> FirstSortOrderOptions { get; } =
    [
        ListSortOrder.ByTitle,
        ListSortOrder.ByOriginalTitle,
        ListSortOrder.ByTitleSimple,
        ListSortOrder.ByOriginalTitleSimple,
        ListSortOrder.ByYear
    ];

    private ImmutableDictionary<ListSortOrder, ImmutableList<ListSortOrder>> SecondSortOrderOptions { get; } =
        new Dictionary<ListSortOrder, ImmutableList<ListSortOrder>>()
        {
            [ListSortOrder.ByTitle] = [ListSortOrder.ByYear],
            [ListSortOrder.ByOriginalTitle] = [ListSortOrder.ByYear],
            [ListSortOrder.ByTitleSimple] = [ListSortOrder.ByYear],
            [ListSortOrder.ByOriginalTitleSimple] = [ListSortOrder.ByYear],
            [ListSortOrder.ByYear] = [ListSortOrder.ByTitleSimple, ListSortOrder.ByOriginalTitleSimple],
        }.ToImmutableDictionary();

    private ImmutableList<ListSortDirection> SortDirectionOptions { get; } =
    [
        ListSortDirection.Ascending,
        ListSortDirection.Descending
    ];

    protected override void OnInitialized()
    {
        this.SubsribeToSuccessfulResult<FetchListSettingsResultAction>(this.SetPropertyValues);
        this.SubsribeToSuccessfulResult<FetchAllCulturesResultAction>(this.SetPropertyValues);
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

    private void SetPropertyValues()
    {
        this.FormModel.AllCultures = this.State.Value.AllCultures.ToImmutableDictionary(culture => culture.Id);
        this.FormModel.CopyFrom(this.State.Value.ListSettingsModel?.Config);
    }

    private Task<IEnumerable<SimpleCultureModel>> SearchCultures(string value, CancellationToken token)
    {
        if (String.IsNullOrWhiteSpace(value))
        {
            return Task.FromResult<IEnumerable<SimpleCultureModel>>(this.State.Value.AllCultures);
        }

        var trimmedValue = value.Trim();

        var result = this.State.Value
            .AllCultures
            .Where(culture => culture.DisplayName.Contains(trimmedValue, StringComparison.InvariantCultureIgnoreCase));

        return Task.FromResult(result);
    }
}
