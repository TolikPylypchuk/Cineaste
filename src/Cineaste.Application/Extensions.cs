namespace Cineaste.Application;

internal static class Extensions
{
    extension(IImdbIdentifyable entity)
    {
        public async Task SetImdbRating(CineasteDbContext dbContext, CancellationToken token) =>
            entity.ImdbRating = entity.ImdbId is { } imdbId
                ? ((await dbContext.SavedImdbRatings.FindAsync([imdbId], token))?.Rating)
                : null;

    }
}
