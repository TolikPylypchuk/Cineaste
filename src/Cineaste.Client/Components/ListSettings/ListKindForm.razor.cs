namespace Cineaste.Client.Components.ListSettings;

public partial class ListKindForm
{
    [Parameter]
    public override ListKindFormModel FormModel { get; set; } = null!;

    [Parameter]
    public EventCallback Changed { get; set; }

    public async Task OnNameChanged(string name)
    {
        this.FormModel.Name = name;
        await this.Changed.InvokeAsync();
    }

    public async Task OnWatchedColorChanged(string color)
    {
        this.FormModel.WatchedColor = color;
        await this.Changed.InvokeAsync();
    }

    public async Task OnNotWatchedColorChanged(string color)
    {
        this.FormModel.NotWatchedColor = color;
        await this.Changed.InvokeAsync();
    }

    public async Task OnNotReleasedColorChanged(string color)
    {
        this.FormModel.NotReleasedColor = color;
        await this.Changed.InvokeAsync();
    }
}
