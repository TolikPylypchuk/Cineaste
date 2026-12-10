namespace Cineaste.Application.Services;

public sealed partial class ListSettingsService(CineasteDbContext dbContext, ILogger<ListSettingsService> logger)
{
    private readonly CineasteDbContext dbContext = dbContext;

    public async Task<ListConfigurationModel> UpdateListConfiguration(
        Id<CineasteList> listId,
        Validated<ListConfigurationRequest> request,
        CancellationToken token)
    {
        this.LogUpdateListConfiguration(listId);

        var list = await this.dbContext.Lists
            .Include(list => list.Configuration)
            .SingleOrDefaultAsync(list => list.Id == listId, token)
            ?? throw new ListNotFoundException(listId);

        list.Configuration.Update(request);

        await this.dbContext.SaveChangesAsync(token);

        return list.Configuration.ToListConfigurationModel();
    }

    public async Task<ImmutableList<ListKindModel>> UpdateListMovieKinds(
        Id<CineasteList> listId,
        Validated<ListKindsRequest> request,
        CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public async Task<ImmutableList<ListKindModel>> UpdateListSeriesKinds(
        Id<CineasteList> listId,
        Validated<ListKindsRequest> request,
        CancellationToken token)
    {
        throw new NotImplementedException();
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating list {ListId} configuration")]
    private partial void LogUpdateListConfiguration(Id<CineasteList> listId);
}
