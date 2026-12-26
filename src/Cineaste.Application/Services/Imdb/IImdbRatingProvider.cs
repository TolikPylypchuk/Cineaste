namespace Cineaste.Application.Services.Imdb;

public interface IImdbRatingProvider
{
    Task<Stream?> GetRawImdbRatings(CancellationToken token = default);
}
