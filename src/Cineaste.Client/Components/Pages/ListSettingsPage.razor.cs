using Cineaste.Client.Store.ListSettingsPage;

namespace Cineaste.Client.Components.Pages;

public partial class ListSettingsPage
{
    protected override void OnInitialized()
    {
        this.FetchSettings();
        base.OnInitialized();
    }

    private void FetchSettings()
    {
        this.Dispatcher.Dispatch(new FetchListSettingsAction());

        if (this.State.Value.AllCultures.Count == 0)
        {
            this.Dispatcher.Dispatch(new FetchAllCulturesAction());
        }
    }
}
