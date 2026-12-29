namespace Cineaste.Core.Domain.Posters;

public interface IPoster
{
    byte[] Data { get; }

    string ContentType { get; }
}
