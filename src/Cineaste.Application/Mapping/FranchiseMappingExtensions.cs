namespace Cineaste.Application.Mapping;

public static class FranchiseMappingExtensions
{
    extension(Franchise franchise)
    {
        public FranchiseModel ToFranchiseModel(IPosterUrlProvider posterUrlProvider) =>
            new(
                franchise.Id.Value,
                franchise.AllTitles.ToTitleModels(isOriginal: false),
                franchise.AllTitles.ToTitleModels(isOriginal: true),
                franchise.Children.ToItemModels(),
                franchise.KindSource == FranchiseKindSource.Movie
                    ? franchise.MovieKind.ToListKindModel()
                    : franchise.SeriesKind.ToListKindModel(),
                franchise.KindSource,
                franchise.ShowTitles,
                franchise.IsLooselyConnected,
                franchise.ContinueNumbering,
                franchise.ActiveColor.HexValue,
                franchise.TmdbId?.Value,
                franchise.ListItem?.SequenceNumber ?? 0,
                posterUrlProvider.GetPosterUrl(franchise.Id, franchise.PosterHash),
                franchise.FranchiseItem.ToFranchiseItemInfoModel());

        public FranchiseUpdateResult Update(
            Validated<FranchiseRequest> request,
            MovieKind movieKind,
            SeriesKind seriesKind,
            IEnumerable<Movie> movies,
            IEnumerable<Series> series,
            IEnumerable<Franchise> franchises)
        {
            franchise.MovieKind = movieKind;
            franchise.SeriesKind = seriesKind;
            franchise.KindSource = request.Value.KindSource;

            franchise.TmdbId = TmdbId.Nullable(request.Value.TmdbId);

            franchise.ShowTitles = request.Value.ShowTitles;
            franchise.IsLooselyConnected = request.Value.IsLooselyConnected;
            franchise.ContinueNumbering = request.Value.ContinueNumbering;

            franchise.ReplaceTitles(request.Value);

            var items = request.Value.Items.ToDictionary(item => (item.Id, item.Type), item => item);

            var removedItems = franchise.RemoveMissingItems(items);

            UpdateItems(movies, franchise.FindMovie, franchise.AttachMovie, items, FranchiseItemType.Movie);
            UpdateItems(series, franchise.FindSeries, franchise.AttachSeries, items, FranchiseItemType.Series);
            UpdateItems(
                franchises, franchise.FindFranchise, franchise.AttachFranchise, items, FranchiseItemType.Franchise);

            franchise.SetSequenceNumbersForChildren();
            franchise.SetListItemProperties();

            return new FranchiseUpdateResult(removedItems);
        }

        private ImmutableList<FranchiseItem> RemoveMissingItems(
            Dictionary<(Guid, FranchiseItemType), FranchiseItemRequest> itemsById)
        {
            var items = franchise.Children
                .Where(item =>
                {
                    var id = item.Select(m => m.Id.Value, s => s.Id.Value, ls => ls.Id.Value, f => f.Id.Value);

                    var type = item.Select(
                        m => FranchiseItemType.Movie,
                        s => FranchiseItemType.Series,
                        ls => FranchiseItemType.LimitedSeries,
                        f => FranchiseItemType.Franchise);

                    return !itemsById.ContainsKey((id, type));
                })
                .ToImmutableList();

            foreach (var item in items)
            {
                item.Do(
                    franchise.DetachMovie,
                    franchise.DetachSeries,
                    franchise.DetachLimitedSeries,
                    franchise.DetachFranchise);

                item.SetListItemProperties();
            }

            return items;
        }

        private void ReplaceTitles(FranchiseRequest request)
        {
            franchise.ReplaceTitles(
                request.Titles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: false);

            franchise.ReplaceTitles(
                request.OriginalTitles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: true);
        }
    }

    extension(FranchiseItem? item)
    {
        [return: NotNullIfNotNull(nameof(item))]
        public FranchiseItemInfoModel? ToFranchiseItemInfoModel() =>
            item is not null
                ? new(
                    item.ParentFranchise.Id.Value,
                    item.RootFranchiseId.Value,
                    item.SequenceNumber,
                    item.DisplayNumber,
                    item.IsFirst,
                    item.IsLast,
                    item.ParentFranchise.IsLooselyConnected)
                : null;
    }

    extension(FranchiseItem item)
    {
        private Id<Franchise> RootFranchiseId =>
            item.ParentFranchise.FranchiseItem is { } parentItem
                ? parentItem.RootFranchiseId
                : item.ParentFranchise.Id;
    }

    extension(Validated<FranchiseRequest> request)
    {
        public Franchise ToFranchise(
            Id<Franchise> id,
            MovieKind movieKind,
            SeriesKind seriesKind,
            IReadOnlyDictionary<Id<Movie>, Movie> moviesById,
            IReadOnlyDictionary<Id<Series>, Series> seriesById,
            IReadOnlyDictionary<Id<Franchise>, Franchise> franchisesById)
        {
            var franchise = new Franchise(
                id,
                request.Value.ToTitles(),
                movieKind,
                seriesKind,
                request.Value.KindSource,
                request.Value.ShowTitles,
                request.Value.IsLooselyConnected,
                request.Value.ContinueNumbering)
            {
                TmdbId = TmdbId.Nullable(request.Value.TmdbId)
            };

            foreach (var item in request.Value.Items.OrderBy(item => item.SequenceNumber))
            {
                switch (item.Type)
                {
                    case FranchiseItemType.Movie:
                        franchise.AttachMovie(moviesById[Id.For<Movie>(item.Id)], item.ShouldDisplayNumber);
                        break;
                    case FranchiseItemType.Series:
                        franchise.AttachSeries(seriesById[Id.For<Series>(item.Id)], item.ShouldDisplayNumber);
                        break;
                    case FranchiseItemType.Franchise:
                        franchise.AttachFranchise(franchisesById[Id.For<Franchise>(item.Id)], item.ShouldDisplayNumber);
                        break;
                }
            }

            franchise.SetListItemProperties();

            return franchise;
        }
    }

    extension(IEnumerable<FranchiseItem> items)
    {
        private ImmutableList<FranchiseItemModel> ToItemModels() =>
            [.. items
                .OrderBy(item => item.SequenceNumber)
                .Select(item => item.Select(
                    movie => new FranchiseItemModel(
                        movie.Id.Value,
                        FranchiseItemType.Movie,
                        item.SequenceNumber,
                        item.DisplayNumber,
                        movie.Title.Name,
                        movie.OriginalTitle.Name,
                        movie.Year,
                        movie.Year,
                        movie.ActiveColor.HexValue,
                        movie.ListItem!.SequenceNumber),
                    series => new FranchiseItemModel(
                        series.Id.Value,
                        FranchiseItemType.Series,
                        item.SequenceNumber,
                        item.DisplayNumber,
                        series.Title.Name,
                        series.OriginalTitle.Name,
                        series.StartYear,
                        series.EndYear,
                        series.ActiveColor.HexValue,
                        series.ListItem!.SequenceNumber),
                    limitedSeries => new FranchiseItemModel(
                        limitedSeries.Id.Value,
                        FranchiseItemType.Series,
                        item.SequenceNumber,
                        item.DisplayNumber,
                        limitedSeries.Title.Name,
                        limitedSeries.OriginalTitle.Name,
                        limitedSeries.Period.StartYear,
                        limitedSeries.Period.EndYear,
                        limitedSeries.ActiveColor.HexValue,
                        limitedSeries.ListItem!.SequenceNumber),
                    franchise => new FranchiseItemModel(
                        franchise.Id.Value,
                        FranchiseItemType.Franchise,
                        item.SequenceNumber,
                        item.DisplayNumber,
                        franchise.Title.Name,
                        franchise.OriginalTitle.Name,
                        franchise.StartYear,
                        franchise.EndYear,
                        franchise.ActiveColor.HexValue,
                        franchise.ListItem!.SequenceNumber)))];
    }

    private static void UpdateItems<T>(
        IEnumerable<T> items,
        Func<T, FranchiseItem?> find,
        Func<T, bool, FranchiseItem> add,
        Dictionary<(Guid, FranchiseItemType), FranchiseItemRequest> requestItems,
        FranchiseItemType itemType)
        where T : Entity<T>
    {
        foreach (var item in items)
        {
            var requestItem = requestItems[(item.Id.Value, itemType)];
            var franchiseItem = find(item) ?? add(item, requestItem.ShouldDisplayNumber);

            franchiseItem.SequenceNumber = requestItem.SequenceNumber;

            if (requestItem.ShouldDisplayNumber)
            {
                franchiseItem.DisplayNumber = franchiseItem.SequenceNumber;
            } else
            {
                franchiseItem.DisplayNumber = null;
            }
        }
    }
}
