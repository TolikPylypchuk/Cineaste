namespace Cineaste.Application.Posters;

public static class PosterMappingExtensions
{
    extension(IPoster poster)
    {
        public BinaryContent ToPosterModel() =>
            new(poster.Data, poster.ContentType);
    }
}
