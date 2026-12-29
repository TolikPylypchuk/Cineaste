namespace Cineaste.Persistence.Entities;

public sealed class SavedImdbRating
{
    public ImdbId Id { get; set; }
    public ImdbRating? Rating { get; set; }
    public int? VoteCount { get; set; }
}
