namespace Cineaste.Core.Domain.External.Imdb;

public interface IImdbIdentifyable
{
    ImdbId? ImdbId { get; set; }
    ImdbRating? ImdbRating { get; set; }
}
