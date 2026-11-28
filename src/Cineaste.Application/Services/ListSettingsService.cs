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

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating list {ListId} configuration")]
    private partial void LogUpdateListConfiguration(Id<CineasteList> listId);
}
