namespace Cineaste.Persistence.Entities;

public sealed class SavedImdbRating
{
    public string Id { get; set; } = String.Empty;
    public decimal? Rating { get; set; }
    public int? VoteCount { get; set; }
}
