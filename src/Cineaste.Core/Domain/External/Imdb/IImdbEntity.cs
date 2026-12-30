namespace Cineaste.Core.Domain.External.Imdb;

public interface IImdbEntity
{
    ImdbId? ImdbId { get; set; }
    ImdbRating? ImdbRating { get; set; }
}
