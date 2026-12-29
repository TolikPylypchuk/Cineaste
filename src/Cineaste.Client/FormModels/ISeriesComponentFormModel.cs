using System.ComponentModel;

namespace Cineaste.Client.FormModels;

public interface ISeriesComponentFormModel : INotifyPropertyChanged
{
    public string Title { get; }

    public string Network { get; set; }

    public string Years { get; }

    public int EndYear { get; }

    public int SequenceNumber { get; set; }

    public void UpdateRequest();
}
