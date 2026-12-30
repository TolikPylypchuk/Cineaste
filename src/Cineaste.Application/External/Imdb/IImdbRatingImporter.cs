namespace Cineaste.Application.External.Imdb;

public interface IImdbRatingImporter
{
    Task ImportImdbRatings(CancellationToken token = default);
}
