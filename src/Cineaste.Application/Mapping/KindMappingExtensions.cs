namespace Cineaste.Application.Mapping;

public static class KindMappingExtensions
{
    extension<TKind>(Kind<TKind> kind)
        where TKind : Kind<TKind>
    {
        public ListKindModel ToListKindModel() =>
            new(
                kind.Id.Value,
                kind.Name,
                kind.WatchedColor.HexValue,
                kind.NotWatchedColor.HexValue,
                kind.NotReleasedColor.HexValue,
                kind is MovieKind ? ListKindTarget.Movie : ListKindTarget.Series);

        public ListKindWithUsageModel ToListKindWithUsageModel(bool used) =>
            new(
                kind.Id.Value,
                kind.Name,
                kind.WatchedColor.HexValue,
                kind.NotWatchedColor.HexValue,
                kind.NotReleasedColor.HexValue,
                kind is MovieKind ? ListKindTarget.Movie : ListKindTarget.Series,
                used);

        public void Update(Validated<ListKindRequest> request)
        {
            kind.Name = request.Value.Name;
            kind.WatchedColor = new Color(request.Value.WatchedColor);
            kind.NotWatchedColor = new Color(request.Value.NotWatchedColor);
            kind.NotReleasedColor = new Color(request.Value.NotReleasedColor);
        }
    }

    extension(Validated<ListKindRequest> request)
    {
        public MovieKind ToMovieKind(Id<MovieKind> id) =>
            new(
                id,
                request.Value.Name,
                new Color(request.Value.WatchedColor),
                new Color(request.Value.NotWatchedColor),
                new Color(request.Value.NotReleasedColor));

        public SeriesKind ToSeriesKind(Id<SeriesKind> id) =>
            new(
                id,
                request.Value.Name,
                new Color(request.Value.WatchedColor),
                new Color(request.Value.NotWatchedColor),
                new Color(request.Value.NotReleasedColor));
    }
}
