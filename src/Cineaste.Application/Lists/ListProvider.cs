namespace Cineaste.Application.Lists;

public sealed class ListProvider(CineasteDbContext dbContext)
{
    private readonly CineasteDbContext dbContext = dbContext;

    public async Task<CineasteList> FindList(Id<CineasteList> listId, CancellationToken token)
    {
        var list = await this.dbContext.Lists.SingleOrDefaultAsync(list => list.Id == listId, token)
            ?? throw new ListNotFoundException(listId);

        await this.dbContext.Entry(list)
            .Reference(list => list.Configuration)
            .LoadAsync(token);

        await this.dbContext.Entry(list)
            .Collection(list => list.MovieKinds)
            .LoadAsync(token);

        await this.dbContext.Entry(list)
            .Collection(list => list.SeriesKinds)
            .LoadAsync(token);

        await this.dbContext.Entry(list)
            .Collection(list => list.Items)
            .Query()
            .Include(item => item.Movie)
                .ThenInclude(movie => movie!.AllTitles)
            .Include(item => item.Movie)
                .ThenInclude(movie => movie!.FranchiseItem)
                    .ThenInclude(item => item!.ParentFranchise)
            .Include(item => item.RegularSeries)
                .ThenInclude(regularSeries => regularSeries!.AllTitles)
            .Include(item => item.RegularSeries)
                .ThenInclude(regularSeries => regularSeries!.FranchiseItem)
                    .ThenInclude(item => item!.ParentFranchise)
            .Include(item => item.RegularSeries)
                .ThenInclude(regularSeries => regularSeries!.Seasons)
                    .ThenInclude(season => season.Parts)
            .Include(item => item.RegularSeries)
                .ThenInclude(regularSeries => regularSeries!.Seasons)
                    .ThenInclude(season => season.AllTitles)
            .Include(item => item.RegularSeries)
                .ThenInclude(regularSeries => regularSeries!.SpecialEpisodes)
                    .ThenInclude(episode => episode.AllTitles)
            .Include(item => item.LimitedSeries)
                .ThenInclude(limitedSeries => limitedSeries!.AllTitles)
            .Include(item => item.LimitedSeries)
                .ThenInclude(limitedSeries => limitedSeries!.FranchiseItem)
                    .ThenInclude(item => item!.ParentFranchise)
            .Include(item => item.Franchise)
                .ThenInclude(franchise => franchise!.AllTitles)
            .Include(item => item.Franchise)
                .ThenInclude(franchise => franchise!.FranchiseItem)
                    .ThenInclude(item => item!.ParentFranchise)
            .AsSplitQuery()
            .LoadAsync(token);

        return list;
    }
}
