namespace Cineaste.Application.Series;

public sealed partial class RegularSeriesService(
    CineasteDbContext dbContext,
    IPosterProvider posterProvider,
    IPosterUrlProvider posterUrlProvider,
    IImdbRatingUpdater imdbRatingUpdater,
    ITmdbRatingUpdater tmdbRatingUpdater,
    ILogger<RegularSeriesService> logger)
{
    private readonly CineasteDbContext dbContext = dbContext;
    private readonly IPosterProvider posterProvider = posterProvider;
    private readonly IPosterUrlProvider posterUrlProvider = posterUrlProvider;
    private readonly IImdbRatingUpdater imdbRatingUpdater = imdbRatingUpdater;
    private readonly ITmdbRatingUpdater tmdbRatingUpdater = tmdbRatingUpdater;

    public async Task<RegularSeriesModel> GetRegularSeries(
        Id<CineasteList> listId, Id<RegularSeries> id, CancellationToken token)
    {
        this.LogGetRegularSeries(id, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, id, token);

        return regularSeries.ToRegularSeriesModel(this.posterUrlProvider);
    }

    public async Task<RegularSeriesModel> AddRegularSeries(
        Id<CineasteList> listId,
        Validated<RegularSeriesRequest> request,
        CancellationToken token)
    {
        this.LogAddRegularSeries(listId);

        var list = await this.FindList(listId, token);
        var kind = this.FindKind(list, Id.For<SeriesKind>(request.Value.KindId));

        var regularSeries = request.ToRegularSeries(Id.Create<RegularSeries>(), kind);

        if (request.Value.ParentFranchiseId is Guid franchiseId)
        {
            var franchise = this.FindFranchise(list, Id.For<Franchise>(franchiseId));
            var franchiseItem = franchise.AttachRegularSeries(regularSeries, true);
            this.dbContext.FranchiseItems.Add(franchiseItem);
        }

        list.AddRegularSeries(regularSeries);
        list.SortItems();

        await this.imdbRatingUpdater.UpdateImdbRating(regularSeries, token);
        await this.tmdbRatingUpdater.UpdateTmdbRating(regularSeries, token);

        dbContext.RegularSeries.Add(regularSeries);
        await dbContext.SaveChangesAsync(token);

        return regularSeries.ToRegularSeriesModel(this.posterUrlProvider);
    }

    public async Task<RegularSeriesModel> UpdateRegularSeries(
        Id<CineasteList> listId,
        Id<RegularSeries> id,
        Validated<RegularSeriesRequest> request,
        CancellationToken token)
    {
        this.LogUpdateRegularSeries(id, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, id, token);

        var kind = this.FindKind(list, Id.For<SeriesKind>(request.Value.KindId));

        var oldImdbId = regularSeries.ImdbId;
        var oldTmdbId = regularSeries.TmdbId;

        regularSeries.Update(request, kind);
        regularSeries.ListItem?.SetProperties(regularSeries);

        list.SortItems();

        if (oldImdbId != regularSeries.ImdbId)
        {
            await this.imdbRatingUpdater.UpdateImdbRating(regularSeries, token);
        }

        if (oldTmdbId != regularSeries.TmdbId)
        {
            await this.tmdbRatingUpdater.UpdateTmdbRating(regularSeries, token);
        }

        await dbContext.SaveChangesAsync(token);

        return regularSeries.ToRegularSeriesModel(this.posterUrlProvider);
    }

    public async Task RemoveRegularSeries(Id<CineasteList> listId, Id<RegularSeries> id, CancellationToken token)
    {
        this.LogRemoveRegularSeries(id, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, id, token);

        if (regularSeries.FranchiseItem is { } item)
        {
            item.ParentFranchise.DetachSeries(regularSeries);
        }

        list.RemoveRegularSeries(regularSeries);
        list.SortItems();

        this.dbContext.ListItems.Remove(regularSeries.ListItem!);
        this.dbContext.RegularSeries.Remove(regularSeries);
        await this.dbContext.SaveChangesAsync(token);
    }

    public async Task<LimitedSeriesModel> ConvertToLimitedSeries(
        Id<CineasteList> listId,
        Id<RegularSeries> id,
        CancellationToken token)
    {
        this.LogConvertRegularSeriesToLimitedSeries(id, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, id, token);

        if (regularSeries.Seasons.Count != 1 ||
            regularSeries.Seasons.First().Parts.Count != 1 ||
            regularSeries.SpecialEpisodes.Count != 0)
        {
            throw new CannotConvertToLimitedSeriesException(id);
        }

        var season = regularSeries.Seasons.First();
        var part = season.Parts.First();

        var poster = await this.dbContext.SeasonPosters
            .FirstOrDefaultAsync(poster => poster.SeasonPart.Id == part.Id, token);

        var limitedSeries = new LimitedSeries(
            Id.Create<LimitedSeries>(),
            regularSeries.AllTitles.Select(title => title with { }),
            part.Period,
            regularSeries.WatchStatus,
            regularSeries.ReleaseStatus,
            season.Network,
            regularSeries.Kind)
        {
            ImdbId = regularSeries.ImdbId,
            RottenTomatoesId = regularSeries.RottenTomatoesId,
            RottenTomatoesSubId = part.RottenTomatoesId,
            ImdbRating = regularSeries.ImdbRating,
            TmdbRating = regularSeries.TmdbRating,
            PosterHash = part.PosterHash
        };

        regularSeries.FranchiseItem?.ReplaceSeriesWithLimitedSeries(limitedSeries);
        regularSeries.ListItem?.ReplaceSeriesWithLimitedSeries(limitedSeries);

        this.dbContext.LimitedSeries.Add(limitedSeries);
        this.dbContext.RegularSeries.Remove(regularSeries);

        if (poster is not null)
        {
            var limitedSeriesPoster = new LimitedSeriesPoster(
                Id.Create<LimitedSeriesPoster>(), limitedSeries, poster.Data, poster.ContentType);

            this.dbContext.LimitedSeriesPosters.Add(limitedSeriesPoster);
        }

        await this.dbContext.SaveChangesAsync(token);

        return limitedSeries.ToLimitedSeriesModel(this.posterUrlProvider);
    }

    public async Task<RegularSeriesModel> UpdateRegularSeriesTmdbRating(
        Id<CineasteList> listId, Id<RegularSeries> id, CancellationToken token)
    {
        this.LogUpdateRegularSeriesTmdbId(id, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, id, token);

        await this.tmdbRatingUpdater.UpdateTmdbRating(regularSeries, token);

        await this.dbContext.SaveChangesAsync(token);

        return regularSeries.ToRegularSeriesModel(this.posterUrlProvider);
    }

    public async Task<BinaryContent> GetRegularSeriesPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        CancellationToken token)
    {
        this.LogGetRegularSeriesPoster(regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);

        var poster = await this.dbContext.RegularSeriesPosters
            .Where(poster => poster.RegularSeries == regularSeries)
            .FirstOrDefaultAsync(token)
            ?? throw new RegularSeriesPosterNotFoundException(regularSeriesId);

        return poster.ToPosterModel();
    }

    public async Task<PosterHash> SetRegularSeriesPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        StreamableContent content,
        CancellationToken token) =>
        await this.SetRegularSeriesPoster(listId, regularSeriesId, () => Task.FromResult(content), token);

    public async Task<PosterHash> SetRegularSeriesPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Validated<PosterUrlRequest> request,
        CancellationToken token) =>
        await this.SetRegularSeriesPoster(
            listId, regularSeriesId, () => this.posterProvider.FetchPoster(request, token), token);

    public async Task RemoveRegularSeriesPoster(
        Id<CineasteList> listId, Id<RegularSeries> seriesId, CancellationToken token)
    {
        this.LogRemoveRegularSeriesPoster(seriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, seriesId, token);

        var poster = await this.dbContext.RegularSeriesPosters
            .Where(poster => poster.RegularSeries == regularSeries)
            .FirstOrDefaultAsync(token);

        if (poster is not null)
        {
            this.dbContext.RegularSeriesPosters.Remove(poster);
        }

        regularSeries.PosterHash = null;
        await this.dbContext.SaveChangesAsync(token);
    }

    public async Task<BinaryContent> GetSeasonPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SeasonPart> partId,
        CancellationToken token)
    {
        this.LogGetSeasonPoster(partId, regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);
        var part = this.FindSeasonPart(regularSeries, partId);

        var poster = await this.dbContext.SeasonPosters
            .Where(poster => poster.SeasonPart == part)
            .FirstOrDefaultAsync(token)
            ?? throw new SeasonPosterNotFoundException(partId);

        return poster.ToPosterModel();
    }

    public async Task<PosterHash> SetSeasonPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SeasonPart> partId,
        StreamableContent content,
        CancellationToken token) =>
        await this.SetSeasonPoster(listId, regularSeriesId, partId, () => Task.FromResult(content), token);

    public async Task<PosterHash> SetSeasonPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SeasonPart> partId,
        Validated<PosterUrlRequest> request,
        CancellationToken token) =>
        await this.SetSeasonPoster(
            listId, regularSeriesId, partId, () => this.posterProvider.FetchPoster(request, token), token);

    public async Task RemoveSeasonPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SeasonPart> partId,
        CancellationToken token)
    {
        this.LogRemoveSeasonPoster(partId, regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);
        var part = this.FindSeasonPart(regularSeries, partId);

        var poster = await this.dbContext.SeasonPosters
            .Where(poster => poster.SeasonPart == part)
            .FirstOrDefaultAsync(token);

        if (poster is not null)
        {
            this.dbContext.SeasonPosters.Remove(poster);
        }

        part.PosterHash = null;
        await this.dbContext.SaveChangesAsync(token);
    }

    public async Task<BinaryContent> GetSpecialEpisodePoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SpecialEpisode> episodeId,
        CancellationToken token)
    {
        this.LogGetSpecialEpisodePoster(episodeId, regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);
        var episode = this.FindSpecialEpisode(regularSeries, episodeId);

        var poster = await this.dbContext.SpecialEpisodePosters
            .Where(poster => poster.SpecialEpisode == episode)
            .FirstOrDefaultAsync(token)
            ?? throw new SpecialEpisodePosterNotFoundException(episodeId);

        return poster.ToPosterModel();
    }

    public async Task<PosterHash> SetSpecialEpisodePoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SpecialEpisode> episodeId,
        StreamableContent content,
        CancellationToken token) =>
        await this.SetSpecialEpisodePoster(listId, regularSeriesId, episodeId, () => Task.FromResult(content), token);

    public async Task<PosterHash> SetSpecialEpisodePoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SpecialEpisode> episodeId,
        Validated<PosterUrlRequest> request,
        CancellationToken token) =>
        await this.SetSpecialEpisodePoster(
            listId, regularSeriesId, episodeId, () => this.posterProvider.FetchPoster(request, token), token);

    public async Task RemoveSpecialEpisodePoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SpecialEpisode> episodeId,
        CancellationToken token)
    {
        this.LogRemoveSpecialEpisodePoster(episodeId, regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);
        var episode = this.FindSpecialEpisode(regularSeries, episodeId);

        var poster = await this.dbContext.SpecialEpisodePosters
            .Where(poster => poster.SpecialEpisode == episode)
            .FirstOrDefaultAsync(token);

        if (poster is not null)
        {
            this.dbContext.SpecialEpisodePosters.Remove(poster);
        }

        episode.PosterHash = null;
        await this.dbContext.SaveChangesAsync(token);
    }

    private SeasonPart FindSeasonPart(RegularSeries regularSeries, Id<SeasonPart> partId) =>
        regularSeries.Seasons
            .SelectMany(season => season.Parts)
            .FirstOrDefault(part => part.Id == partId)
            ?? throw new SeasonPartNotFoundException(partId);

    private SpecialEpisode FindSpecialEpisode(RegularSeries regularSeries, Id<SpecialEpisode> episodeId) =>
        regularSeries.SpecialEpisodes
            .FirstOrDefault(episode => episode.Id == episodeId)
            ?? throw new SpecialEpisodeNotFoundException(episodeId);

    private async Task<RegularSeries> FindRegularSeries(
        CineasteList list, Id<RegularSeries> id, CancellationToken token)
    {
        var regularSeries = list.Items
            .Select(item => item.RegularSeries)
            .WhereNotNull()
            .FirstOrDefault(series => series.Id == id)
            ?? throw new RegularSeriesNotFoundException(id);

        await this.dbContext.Entry(regularSeries)
            .Collection(s => s.Seasons)
            .Query()
            .Include(s => s.AllTitles)
            .Include(s => s.Parts)
            .AsSplitQuery()
            .LoadAsync(token);

        await this.dbContext.Entry(regularSeries)
            .Collection(s => s.SpecialEpisodes)
            .Query()
            .Include(e => e.AllTitles)
            .LoadAsync(token);

        await this.dbContext.Entry(regularSeries)
            .Reference(s => s.FranchiseItem)
            .Query()
            .Include(item => item.ParentFranchise)
            .LoadAsync(token);

        if (regularSeries.FranchiseItem is not null)
        {
            await this.LoadFullFranchise(regularSeries.FranchiseItem.ParentFranchise, token);
        }

        return regularSeries;
    }

    private async Task LoadFullFranchise(Franchise franchise, CancellationToken token)
    {
        await this.dbContext.Entry(franchise)
            .Reference(f => f.FranchiseItem)
            .Query()
            .Include(item => item.ParentFranchise)
            .LoadAsync(token);

        if (franchise.FranchiseItem is not null)
        {
            await this.LoadFullFranchise(franchise.FranchiseItem.ParentFranchise, token);
        } else
        {
            await this.LoadChildren(franchise, token);
        }
    }

    private async Task LoadChildren(Franchise franchise, CancellationToken token)
    {
        await this.dbContext.Entry(franchise)
            .Collection(f => f.Children)
            .Query()
            .Include(item => item.Movie)
                .ThenInclude(movie => movie!.AllTitles)
            .Include(item => item.RegularSeries)
                .ThenInclude(regularSeries => regularSeries!.AllTitles)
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
            .Include(item => item.Franchise)
                .ThenInclude(f => f!.AllTitles)
            .LoadAsync(token);

        foreach (var childFranchise in franchise.Children.Select(item => item.Franchise).WhereNotNull())
        {
            await this.LoadChildren(childFranchise, token);
        }
    }

    private async Task<CineasteList> FindList(Id<CineasteList> listId, CancellationToken token)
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

    private SeriesKind FindKind(CineasteList list, Id<SeriesKind> id) =>
        list.SeriesKinds
            .FirstOrDefault(kind => kind.Id == id)
            ?? throw new SeriesKindNotFoundException(id);

    private Franchise FindFranchise(CineasteList list, Id<Franchise> id) =>
        list.Items
            .Select(item => item.Franchise)
            .WhereNotNull()
            .FirstOrDefault(franchise => franchise.Id == id)
            ?? throw new FranchiseNotFoundException(id);

    private Task<PosterHash> SetRegularSeriesPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Func<Task<StreamableContent>> getContent,
        CancellationToken token) =>
        this.SetRegularSeriesPoster(
            listId, regularSeriesId, async () => await (await getContent()).ReadDataAsync(token), token);

    private async Task<PosterHash> SetRegularSeriesPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Func<Task<BinaryContent>> getContent,
        CancellationToken token)
    {
        this.LogSetRegularSeriesPoster(regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);

        var content = await getContent();

        if (await this.dbContext.RegularSeriesPosters
            .FirstOrDefaultAsync(poster => poster.RegularSeries == regularSeries, token) is { } existingPoster)
        {
            this.dbContext.RegularSeriesPosters.Remove(existingPoster);
        }

        var poster = new RegularSeriesPoster(
            Id.Create<RegularSeriesPoster>(), regularSeries, content.Data, content.Type);

        var hash = PosterHash.ForPoster(content.Data);
        regularSeries.PosterHash = hash;

        this.dbContext.RegularSeriesPosters.Add(poster);
        await this.dbContext.SaveChangesAsync(token);

        return hash;
    }

    private Task<PosterHash> SetSeasonPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SeasonPart> partId,
        Func<Task<StreamableContent>> getContent,
        CancellationToken token) =>
        this.SetSeasonPoster(
            listId, regularSeriesId, partId, async () => await (await getContent()).ReadDataAsync(token), token);

    private async Task<PosterHash> SetSeasonPoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SeasonPart> partId,
        Func<Task<BinaryContent>> getContent,
        CancellationToken token)
    {
        this.LogSetSeasonPoster(partId, regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);
        var part = this.FindSeasonPart(regularSeries, partId);

        var content = await getContent();

        if (await this.dbContext.SeasonPosters.FirstOrDefaultAsync(poster => poster.SeasonPart == part, token)
            is { } existingPoster)
        {
            this.dbContext.SeasonPosters.Remove(existingPoster);
        }

        var poster = new SeasonPoster(Id.Create<SeasonPoster>(), part, content.Data, content.Type);

        var hash = PosterHash.ForPoster(content.Data);
        part.PosterHash = hash;

        this.dbContext.SeasonPosters.Add(poster);
        await this.dbContext.SaveChangesAsync(token);

        return hash;
    }

    private Task<PosterHash> SetSpecialEpisodePoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SpecialEpisode> episodeId,
        Func<Task<StreamableContent>> getContent,
        CancellationToken token) =>
        this.SetSpecialEpisodePoster(
            listId, regularSeriesId, episodeId, async () => await (await getContent()).ReadDataAsync(token), token);

    private async Task<PosterHash> SetSpecialEpisodePoster(
        Id<CineasteList> listId,
        Id<RegularSeries> regularSeriesId,
        Id<SpecialEpisode> episodeId,
        Func<Task<BinaryContent>> getContent,
        CancellationToken token)
    {
        this.LogSetSpecialEpisodePoster(episodeId, regularSeriesId, listId);

        var list = await this.FindList(listId, token);
        var regularSeries = await this.FindRegularSeries(list, regularSeriesId, token);
        var episode = this.FindSpecialEpisode(regularSeries, episodeId);

        var content = await getContent();

        if (await this.dbContext.SpecialEpisodePosters
            .FirstOrDefaultAsync(poster => poster.SpecialEpisode == episode, token) is { } existingPoster)
        {
            this.dbContext.SpecialEpisodePosters.Remove(existingPoster);
        }

        var poster = new SpecialEpisodePoster(Id.Create<SpecialEpisodePoster>(), episode, content.Data, content.Type);

        var hash = PosterHash.ForPoster(content.Data);
        episode.PosterHash = hash;

        this.dbContext.SpecialEpisodePosters.Add(poster);
        await this.dbContext.SaveChangesAsync(token);

        return hash;
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Getting regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogGetRegularSeries(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Adding a regular series to list {ListId}")]
    private partial void LogAddRegularSeries(Id<CineasteList> listId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogUpdateRegularSeries(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Removing regular series {RegularSeriesId} from list {ListId}")]
    private partial void LogRemoveRegularSeries(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Converting regular series {RegularSeriesId} to a limited series in list {ListId}")]
    private partial void LogConvertRegularSeriesToLimitedSeries(
        Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Updating the TMDB rating for regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogUpdateRegularSeriesTmdbId(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug, Message = "Getting the poster for regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogGetRegularSeriesPoster(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug, Message = "Setting the poster for regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogSetRegularSeriesPoster(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug, Message = "Removing the poster for regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogRemoveRegularSeriesPoster(Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Getting the poster for season part {PartId} of regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogGetSeasonPoster(
        Id<SeasonPart> partId, Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Setting the poster for season part {PartId} of regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogSetSeasonPoster(
        Id<SeasonPart> partId, Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Removing the poster for season part {PartId} of regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogRemoveSeasonPoster(
        Id<SeasonPart> partId, Id<RegularSeries> regularSeriesId, Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Getting the poster for special episode {EpisodeId} " +
            "of regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogGetSpecialEpisodePoster(
        Id<SpecialEpisode> episodeId,
        Id<RegularSeries> regularSeriesId,
        Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Setting the poster for special episode {EpisodeId} " +
            "of regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogSetSpecialEpisodePoster(
        Id<SpecialEpisode> episodeId,
        Id<RegularSeries> regularSeriesId,
        Id<CineasteList> listId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Removing the poster for special episode {EpisodeId} " +
            "of regular series {RegularSeriesId} in list {ListId}")]
    private partial void LogRemoveSpecialEpisodePoster(
        Id<SpecialEpisode> episodeId,
        Id<RegularSeries> regularSeriesId,
        Id<CineasteList> listId);
}
