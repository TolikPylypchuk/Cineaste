namespace Cineaste.Client.Components.ListSettings;

public partial class ListKindForm
{
    [Parameter]
    public override ListKindFormModel FormModel { get; set; } = null!;

    [Parameter]
    public EventCallback Changed { get; set; }

    [Parameter]
    public EventCallback MovedPrevious { get; set; }

    [Parameter]
    public EventCallback MovedNext { get; set; }

    [Parameter]
    public EventCallback Removed { get; set; }

    private async Task OnNameChanged(string name)
    {
        this.FormModel.Name = name;
        await this.Changed.InvokeAsync();
    }
}
