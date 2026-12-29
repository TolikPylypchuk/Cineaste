namespace Cineaste.Application.Lists;

public static class ListMappingExtensions
{
    extension(CineasteList list)
    {
        public ListModel ToListModel() =>
            new(
                list.Id.Value,
                list.Configuration.ToConfigurationModel(),
                list.MovieKinds.Select(kind => kind.ToListKindModel()).ToImmutableList(),
                list.SeriesKinds.Select(kind => kind.ToListKindModel()).ToImmutableList());

        public ListSettingsModel ToListSettingsModel(IReadOnlySet<Guid> usedKindIds) =>
            new(
                list.Id.Value,
                list.Configuration.ToConfigurationModel(),
                list.MovieKinds
                    .Select(kind => kind.ToListKindWithUsageModel(usedKindIds.Contains(kind.Id.Value)))
                    .ToImmutableList(),
                list.SeriesKinds
                    .Select(kind => kind.ToListKindWithUsageModel(usedKindIds.Contains(kind.Id.Value)))
                    .ToImmutableList());
    }

    extension(ListConfiguration config)
    {
        public ListConfigurationModel ToConfigurationModel() =>
            new(
                config.Culture.ToString(),
                config.DefaultSeasonTitle,
                config.DefaultSeasonOriginalTitle,
                config.SortingConfiguration.FirstSortOrder,
                config.SortingConfiguration.SecondSortOrder,
                config.SortingConfiguration.SortDirection);
    }

    extension(ListItem item)
    {
        public ListItemModel ToListItemModel() =>
            item.Select(item.ToListItemModel, item.ToListItemModel, item.ToListItemModel, item.ToListItemModel);

        public ListItemModel ToListItemModel(Movie movie) =>
            new(
                movie.Id.Value,
                ListItemType.Movie,
                movie.Title.Name,
                movie.OriginalTitle.Name,
                item.StartYear,
                item.EndYear,
                item.ActiveColor?.HexValue ?? String.Empty,
                item.SequenceNumber,
                movie.FranchiseItem.ToFranchiseItemModel());

        public ListItemModel ToListItemModel(RegularSeries series) =>
            new(
                series.Id.Value,
                ListItemType.RegularSeries,
                series.Title.Name,
                series.OriginalTitle.Name,
                item.StartYear,
                item.EndYear,
                item.ActiveColor?.HexValue ?? String.Empty,
                item.SequenceNumber,
                series.FranchiseItem.ToFranchiseItemModel());

        public ListItemModel ToListItemModel(LimitedSeries limitedSeries) =>
            new(
                limitedSeries.Id.Value,
                ListItemType.LimitedSeries,
                limitedSeries.Title.Name,
                limitedSeries.OriginalTitle.Name,
                item.StartYear,
                item.EndYear,
                item.ActiveColor?.HexValue ?? String.Empty,
                item.SequenceNumber,
                limitedSeries.FranchiseItem.ToFranchiseItemModel());

        public ListItemModel ToListItemModel(Franchise franchise) =>
            new(
                franchise.Id.Value,
                ListItemType.Franchise,
                franchise.Title.Name,
                franchise.OriginalTitle.Name,
                item.StartYear,
                item.EndYear,
                item.ActiveColor?.HexValue ?? String.Empty,
                item.SequenceNumber,
                franchise.FranchiseItem.ToFranchiseItemModel());
    }

    extension(FranchiseItem? item)
    {
        [return: NotNullIfNotNull(nameof(item))]
        private ListFranchiseItemModel? ToFranchiseItemModel() =>
            item is not null
                ? new(
                    item.ParentFranchise.Id.Value,
                    item.SequenceNumber,
                    item.DisplayNumber,
                    item.ParentFranchise.IsLooselyConnected)
                : null;
    }
}
