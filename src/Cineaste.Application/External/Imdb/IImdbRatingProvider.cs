namespace Cineaste.Application.External.Imdb;

public interface IImdbRatingProvider
{
    Task<Stream?> GetRawImdbRatings(CancellationToken token = default);
}
