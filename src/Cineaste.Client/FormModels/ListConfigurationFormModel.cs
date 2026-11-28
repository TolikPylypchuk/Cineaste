using System.ComponentModel;

namespace Cineaste.Client.FormModels;

public sealed class ListConfigurationFormModel : FormModelBase<ListConfigurationRequest, ListConfigurationModel>
{
    public string Culture { get; set; } = String.Empty;

    public string DefaultSeasonTitle { get; set; } = String.Empty;
    public string DefaultSeasonOriginalTitle { get; set; } = String.Empty;

    public ListSortOrder FirstSortOrder { get; set; } = ListSortOrder.ByTitle;
    public ListSortOrder SecondSortOrder { get; set; } = ListSortOrder.ByYear;
    public ListSortDirection SortDirection { get; set; } = ListSortDirection.Ascending;

    public ListConfigurationFormModel() =>
        this.FinishInitialization();

    public override ListConfigurationRequest CreateRequest() =>
        new(
            this.Culture,
            this.DefaultSeasonTitle,
            this.DefaultSeasonOriginalTitle,
            this.FirstSortOrder,
            this.SecondSortOrder,
            this.SortDirection);

    protected override void CopyFromModel()
    {
        var config = this.BackingModel;

        this.Culture = config?.Culture ?? String.Empty;

        this.DefaultSeasonTitle = config?.DefaultSeasonTitle ?? String.Empty;
        this.DefaultSeasonOriginalTitle = config?.DefaultSeasonOriginalTitle ?? String.Empty;

        this.FirstSortOrder = config?.FirstSortOrder ?? ListSortOrder.ByTitle;
        this.SecondSortOrder = config?.SecondSortOrder ?? ListSortOrder.ByYear;
        this.SortDirection = config?.SortDirection ?? ListSortDirection.Ascending;
    }
}
