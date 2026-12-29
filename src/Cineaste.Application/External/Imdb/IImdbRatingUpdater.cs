namespace Cineaste.Application.External.Imdb;

public interface IImdbRatingUpdater
{
    Task UpdateImdbRatings(CancellationToken token = default);
}
