namespace Cineaste.Application.Services.Imdb;

public interface IImdbRatingUpdater
{
    Task UpdateImdbRatings(CancellationToken token = default);
}
