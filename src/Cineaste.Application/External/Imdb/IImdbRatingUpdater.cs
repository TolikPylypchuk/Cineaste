namespace Cineaste.Application.External.Imdb;

public interface IImdbRatingUpdater
{
    Task UpdateImdbRating(IImdbEntity entity, CancellationToken token = default);
}
