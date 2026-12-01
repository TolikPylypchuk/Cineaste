using System.ComponentModel;

namespace Cineaste.Client.FormModels;

public sealed class ListConfigurationFormModel : FormModelBase<ListConfigurationRequest, ListConfigurationModel>
{
    private static readonly SimpleCultureModel DefaultCulture =
        new(String.Empty, CultureInfo.InvariantCulture.DisplayName);

    public SimpleCultureModel Culture { get; set; } = DefaultCulture;

    public string DefaultSeasonTitle { get; set; } = String.Empty;
    public string DefaultSeasonOriginalTitle { get; set; } = String.Empty;

    public ListSortOrder FirstSortOrder
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                this.SecondSortOrder = value == ListSortOrder.ByYear
                    ? ListSortOrder.ByTitleSimple
                    : ListSortOrder.ByYear;
            }
        }
    } = ListSortOrder.ByTitle;

    public ListSortOrder SecondSortOrder { get; set; } = ListSortOrder.ByYear;
    public ListSortDirection SortDirection { get; set; } = ListSortDirection.Ascending;

    public ImmutableDictionary<string, SimpleCultureModel> AllCultures { get; set; } = [];

    public ListConfigurationFormModel() =>
        this.FinishInitialization();

    public override ListConfigurationRequest CreateRequest() =>
        new(
            this.Culture.Id,
            this.DefaultSeasonTitle,
            this.DefaultSeasonOriginalTitle,
            this.FirstSortOrder,
            this.SecondSortOrder,
            this.SortDirection);

    protected override void CopyFromModel()
    {
        var config = this.BackingModel;

        this.Culture = this.AllCultures.GetValueOrDefault(config?.Culture ?? DefaultCulture.Id, DefaultCulture);

        this.DefaultSeasonTitle = config?.DefaultSeasonTitle ?? String.Empty;
        this.DefaultSeasonOriginalTitle = config?.DefaultSeasonOriginalTitle ?? String.Empty;

        this.FirstSortOrder = config?.FirstSortOrder ?? ListSortOrder.ByTitle;
        this.SecondSortOrder = config?.SecondSortOrder ?? ListSortOrder.ByYear;
        this.SortDirection = config?.SortDirection ?? ListSortDirection.Ascending;
    }
}
