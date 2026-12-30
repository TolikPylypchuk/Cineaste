namespace Cineaste.Application.External.Imdb;

internal sealed class ImdbRatingUpdater(CineasteDbContext dbContext) : IImdbRatingUpdater
{
    public async Task UpdateImdbRating(IImdbEntity entity, CancellationToken token = default) =>
        entity.ImdbRating = entity.ImdbId is { } imdbId
            ? ((await dbContext.SavedImdbRatings.FindAsync([imdbId], token))?.Rating)
            : null;
}
