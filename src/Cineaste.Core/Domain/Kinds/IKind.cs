namespace Cineaste.Core.Domain.Kinds;

public interface IKind
{
    public string Name { get; set; }

    public Color WatchedColor { get; set; }

    public Color NotWatchedColor { get; set; }

    public Color NotReleasedColor { get; set; }

    public int SequenceNumber { get; set; }
}
