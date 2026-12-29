namespace Cineaste.Shared.Mapping;

public static class MappingExtensions
{
    extension(MovieModel movie)
    {
        public ListItemModel ToListItemModel() =>
            new(
                movie.Id,
                ListItemType.Movie,
                movie.Titles.First().Name,
                movie.OriginalTitles.First().Name,
                movie.Year,
                movie.Year,
                movie.ListItemColor,
                movie.ListSequenceNumber,
                movie.FranchiseItem.ToListFranchiseItem());
    }

    extension(RegularSeriesModel regularSeries)
    {
        public ListItemModel ToListItemModel() =>
            new(
                regularSeries.Id,
                ListItemType.RegularSeries,
                regularSeries.Titles.First().Name,
                regularSeries.OriginalTitles.First().Name,
                regularSeries.StartYear,
                regularSeries.EndYear,
                regularSeries.ListItemColor,
                regularSeries.ListSequenceNumber,
                regularSeries.FranchiseItem.ToListFranchiseItem());
    }

    extension(LimitedSeriesModel limitedSeries)
    {
        public ListItemModel ToListItemModel() =>
            new(
                limitedSeries.Id,
                ListItemType.LimitedSeries,
                limitedSeries.Titles.First().Name,
                limitedSeries.OriginalTitles.First().Name,
                limitedSeries.Period.StartYear,
                limitedSeries.Period.EndYear,
                limitedSeries.ListItemColor,
                limitedSeries.ListSequenceNumber,
                limitedSeries.FranchiseItem.ToListFranchiseItem());
    }

    extension(FranchiseModel franchise)
    {
        public ListItemModel ToListItemModel() =>
            new(
                franchise.Id,
                ListItemType.Franchise,
                franchise.Titles.First().Name,
                franchise.OriginalTitles.First().Name,
                franchise.Items.Select(item => item.StartYear).Min(),
                franchise.Items.Select(item => item.EndYear).Max(),
                franchise.ListItemColor,
                franchise.ListSequenceNumber,
                franchise.FranchiseItem.ToListFranchiseItem());
    }

    extension(FranchiseItemInfoModel? item)
    {
        [return: NotNullIfNotNull(nameof(item))]
        public ListFranchiseItemModel? ToListFranchiseItem() =>
            item is not null
                ? new(item.ParentFranchiseId, item.SequenceNumber, item.DisplayNumber, item.IsLooselyConnected)
                : null;
    }

    extension(FranchiseItemType type)
    {
        public ListItemType ToListItemType() =>
            type switch
            {
                FranchiseItemType.Movie => ListItemType.Movie,
                FranchiseItemType.RegularSeries => ListItemType.RegularSeries,
                FranchiseItemType.LimitedSeries => ListItemType.LimitedSeries,
                _ => ListItemType.Franchise
            };
    }

    extension(ListItemType type)
    {
        public FranchiseItemType ToFranchiseItemType() =>
            type switch
            {
                ListItemType.Movie => FranchiseItemType.Movie,
                ListItemType.RegularSeries => FranchiseItemType.RegularSeries,
                ListItemType.LimitedSeries => FranchiseItemType.LimitedSeries,
                _ => FranchiseItemType.Franchise,
            };
    }
}
