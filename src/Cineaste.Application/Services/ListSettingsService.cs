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
        this.LogUpdateMovieKinds(listId);

        var list = await this.GetListForMovieKinds(listId, token);

        var allKinds = list.MovieKinds.ToImmutableDictionary(kind => kind.Id);

        this.EnsureMovieKindsBelongToList(request.Value, allKinds.Keys);

        var deletedKinds = this.EnsureDeletedMovieKindsNotUsed(request.Value, list);

        list.ClearMovieKinds();

        foreach (var kindRequest in request.Value.Kinds)
        {
            var validKindRequest = kindRequest.Validated();

            var kind = kindRequest.Id is { } id
                ? this.UpdateMovieKind(validKindRequest, allKinds, id)
                : this.AddMovieKind(validKindRequest);

            list.AddMovieKind(kind);
        }

        this.ReplaceFranchiseDeletedMovieKinds(list, deletedKinds);

        this.dbContext.MovieKinds.RemoveRange(deletedKinds);
        await this.dbContext.SaveChangesAsync(token);

        return [.. list.MovieKinds.Select(kind => kind.ToListKindModel())];
    }

    public async Task<ImmutableList<ListKindModel>> UpdateListSeriesKinds(
        Id<CineasteList> listId,
        Validated<ListKindsRequest> request,
        CancellationToken token)
    {
        this.LogUpdateSeriesKinds(listId);

        var list = await this.GetListForSeriesKinds(listId, token);

        var allKinds = list.SeriesKinds.ToImmutableDictionary(kind => kind.Id);

        this.EnsureSeriesKindsBelongToList(request.Value, allKinds.Keys);

        var deletedKinds = this.EnsureDeletedSeriesKindsNotUsed(request.Value, list);

        list.ClearSeriesKinds();

        foreach (var kindRequest in request.Value.Kinds)
        {
            var validKindRequest = kindRequest.Validated();

            var kind = kindRequest.Id is { } id
                ? this.UpdateSeriesKind(validKindRequest, allKinds, id)
                : this.AddSeriesKind(validKindRequest);

            list.AddSeriesKind(kind);
        }

        this.ReplaceFranchiseDeletedSeriesKinds(list, deletedKinds);

        this.dbContext.SeriesKinds.RemoveRange(deletedKinds);
        await this.dbContext.SaveChangesAsync(token);

        return [.. list.SeriesKinds.Select(kind => kind.ToListKindModel())];
    }

    private async Task<CineasteList> GetListForMovieKinds(Id<CineasteList> listId, CancellationToken token) =>
        await this.dbContext.Lists
            .Include(list => list.MovieKinds)
            .Include(list => list.Items)
                .ThenInclude(item => item.Movie!)
                    .ThenInclude(movie => movie.Kind)
            .Include(list => list.Items)
                .ThenInclude(item => item.Franchise!)
                    .ThenInclude(franchise => franchise.MovieKind)
            .SingleOrDefaultAsync(list => list.Id == listId, token)
            ?? throw new ListNotFoundException(listId);

    private void EnsureMovieKindsBelongToList(ListKindsRequest request, IEnumerable<Id<MovieKind>> listKinds)
    {
        var missingKindIdsToUpdate = request.Kinds
            .Select(request => request.Id)
            .WhereValueNotNull()
            .Select(Id.For<MovieKind>)
            .Except(listKinds)
            .ToImmutableList();

        if (!missingKindIdsToUpdate.IsEmpty)
        {
            throw new MovieKindNotFoundException(missingKindIdsToUpdate[0]);
        }
    }

    private ImmutableDictionary<Id<MovieKind>, MovieKind> GetUnusedMovieKinds(CineasteList list) =>
        list.MovieKinds
            .Where(kind => !list.Items.Any(item => item.Select(
                movie => movie.Kind.Id == kind.Id,
                series => false,
                limitedSeries => false,
                franchise => franchise.KindSource == FranchiseKindSource.Movie && franchise.MovieKind.Id == kind.Id)))
            .ToImmutableDictionary(kind => kind.Id);

    private ImmutableList<MovieKind> EnsureDeletedMovieKindsNotUsed(ListKindsRequest request, CineasteList list)
    {
        var requestedKindIds = request.Kinds
            .Select(kind => kind.Id)
            .WhereValueNotNull()
            .ToImmutableHashSet();

        var deletedKinds = list.MovieKinds
            .Where(kind => !requestedKindIds.Contains(kind.Id.Value))
            .ToImmutableList();

        var unusedKinds = this.GetUnusedMovieKinds(list);

        var usedDeletedKindIds = deletedKinds
            .Select(kind => kind.Id)
            .Where(kindId => !unusedKinds.ContainsKey(kindId))
            .ToImmutableList();

        if (!usedDeletedKindIds.IsEmpty)
        {
            throw new MovieKindsUsedException(usedDeletedKindIds);
        }

        return deletedKinds;
    }

    private MovieKind AddMovieKind(Validated<ListKindRequest> request)
    {
        var kind = request.ToMovieKind(Id.Create<MovieKind>());
        this.dbContext.MovieKinds.Add(kind);

        return kind;
    }

    private MovieKind UpdateMovieKind(
        Validated<ListKindRequest> request, IReadOnlyDictionary<Id<MovieKind>, MovieKind> allKinds, Guid id)
    {
        var kindId = Id.For<MovieKind>(id);
        var kind = allKinds.GetValueOrDefault(kindId) ?? throw new MovieKindNotFoundException(kindId);

        kind.Update(request);
        return kind;
    }

    private void ReplaceFranchiseDeletedMovieKinds(CineasteList list, IEnumerable<MovieKind> deletedKinds)
    {
        var franchisesWithSeriesKinds = list.Items
            .Select(item => item.Franchise)
            .WhereNotNull()
            .Where(franchise => franchise.KindSource == FranchiseKindSource.Series)
            .Where(franchise => deletedKinds.Contains(franchise.MovieKind));

        foreach (var franchise in franchisesWithSeriesKinds)
        {
            franchise.MovieKind = list.MovieKinds.First();
        }
    }

    private async Task<CineasteList> GetListForSeriesKinds(Id<CineasteList> listId, CancellationToken token) =>
        await this.dbContext.Lists
            .Include(list => list.SeriesKinds)
            .Include(list => list.Items)
                .ThenInclude(item => item.Series!)
                    .ThenInclude(series => series.Kind)
            .Include(list => list.Items)
                .ThenInclude(item => item.LimitedSeries!)
                    .ThenInclude(limitedSeries => limitedSeries.Kind)
            .Include(list => list.Items)
                .ThenInclude(item => item.Franchise!)
                    .ThenInclude(franchise => franchise.MovieKind)
            .SingleOrDefaultAsync(list => list.Id == listId, token)
            ?? throw new ListNotFoundException(listId);

    private void EnsureSeriesKindsBelongToList(ListKindsRequest request, IEnumerable<Id<SeriesKind>> listKinds)
    {
        var missingKindIdsToUpdate = request.Kinds
            .Select(request => request.Id)
            .WhereValueNotNull()
            .Select(Id.For<SeriesKind>)
            .Except(listKinds)
            .ToImmutableList();

        if (!missingKindIdsToUpdate.IsEmpty)
        {
            throw new SeriesKindNotFoundException(missingKindIdsToUpdate[0]);
        }
    }

    private ImmutableDictionary<Id<SeriesKind>, SeriesKind> GetUnusedSeriesKinds(CineasteList list) =>
        list.SeriesKinds
            .Where(kind => !list.Items.Any(item => item.Select(
                movie => false,
                series => series.Kind.Id == kind.Id,
                limitedSeries => limitedSeries.Kind.Id == kind.Id,
                franchise => franchise.KindSource == FranchiseKindSource.Series && franchise.SeriesKind.Id == kind.Id)))
            .ToImmutableDictionary(kind => kind.Id);

    private ImmutableList<SeriesKind> EnsureDeletedSeriesKindsNotUsed(ListKindsRequest request, CineasteList list)
    {
        var requestedKindIds = request.Kinds
            .Select(kind => kind.Id)
            .WhereValueNotNull()
            .ToImmutableHashSet();

        var deletedKinds = list.SeriesKinds
            .Where(kind => !requestedKindIds.Contains(kind.Id.Value))
            .ToImmutableList();

        var unusedKinds = this.GetUnusedSeriesKinds(list);

        var usedDeletedKindIds = deletedKinds
            .Select(kind => kind.Id)
            .Where(kindId => !unusedKinds.ContainsKey(kindId))
            .ToImmutableList();

        if (!usedDeletedKindIds.IsEmpty)
        {
            throw new SeriesKindsUsedException(usedDeletedKindIds);
        }

        return deletedKinds;
    }

    private SeriesKind AddSeriesKind(Validated<ListKindRequest> request)
    {
        var kind = request.ToSeriesKind(Id.Create<SeriesKind>());
        this.dbContext.SeriesKinds.Add(kind);

        return kind;
    }

    private SeriesKind UpdateSeriesKind(
        Validated<ListKindRequest> request, IReadOnlyDictionary<Id<SeriesKind>, SeriesKind> allKinds, Guid id)
    {
        var kindId = Id.For<SeriesKind>(id);
        var kind = allKinds.GetValueOrDefault(kindId) ?? throw new SeriesKindNotFoundException(kindId);

        kind.Update(request);
        return kind;
    }

    private void ReplaceFranchiseDeletedSeriesKinds(CineasteList list, IEnumerable<SeriesKind> deletedKinds)
    {
        var franchisesWithMovieKinds = list.Items
            .Select(item => item.Franchise)
            .WhereNotNull()
            .Where(franchise => franchise.KindSource == FranchiseKindSource.Movie)
            .Where(franchise => deletedKinds.Contains(franchise.SeriesKind));

        foreach (var franchise in franchisesWithMovieKinds)
        {
            franchise.SeriesKind = list.SeriesKinds.First();
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating list {ListId} configuration")]
    private partial void LogUpdateListConfiguration(Id<CineasteList> listId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating movie kinds for list {ListId}")]
    private partial void LogUpdateMovieKinds(Id<CineasteList> listId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating series kinds for list {ListId}")]
    private partial void LogUpdateSeriesKinds(Id<CineasteList> listId);
}
