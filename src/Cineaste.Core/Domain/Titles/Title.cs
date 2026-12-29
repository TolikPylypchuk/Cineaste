namespace Cineaste.Core.Domain.Titles;

public sealed record Title
{
    public string Name { get; }

    public int SequenceNumber
    {
        get;
        set => field = Require.Positive(value);
    }

    public bool IsOriginal { get; }

    public Title(string name, int sequenceNumber, bool isOriginal)
    {
        this.Name = Require.NotBlank(name);
        this.SequenceNumber = sequenceNumber;
        this.IsOriginal = isOriginal;
    }
}
