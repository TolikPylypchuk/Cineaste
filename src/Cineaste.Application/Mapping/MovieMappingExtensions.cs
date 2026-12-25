namespace Cineaste.Application.Mapping;

public static class MovieMappingExtensions
{
    extension(Movie movie)
    {
        public MovieModel ToMovieModel(IPosterUrlProvider posterUrlProvider) =>
            new(
                movie.Id.Value,
                movie.AllTitles.ToTitleModels(isOriginal: false),
                movie.AllTitles.ToTitleModels(isOriginal: true),
                movie.Year,
                movie.IsWatched,
                movie.IsReleased,
                movie.Kind.ToListKindModel(),
                movie.ImdbId?.Value,
                movie.TmdbId?.Value,
                movie.RottenTomatoesId?.Value,
                movie.ImdbRating?.Value,
                movie.TmdbRating?.Value,
                movie.ActiveColor.HexValue,
                movie.ListItem?.SequenceNumber ?? 0,
                posterUrlProvider.GetPosterUrl(movie.Id, movie.PosterHash),
                movie.FranchiseItem.ToFranchiseItemInfoModel());

        public void Update(Validated<MovieRequest> request, MovieKind kind)
        {
            movie.ReplaceTitles(
                request.Value.Titles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: false);

            movie.ReplaceTitles(
                request.Value.OriginalTitles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: true);

            movie.Year = request.Value.Year;
            movie.IsWatched = request.Value.IsWatched;
            movie.IsReleased = request.Value.IsReleased;
            movie.Kind = kind;
            movie.ImdbId = ImdbId.Nullable(request.Value.ImdbId);
            movie.TmdbId = TmdbId.Nullable(request.Value.TmdbId);
            movie.RottenTomatoesId = RottenTomatoesId.Nullable(request.Value.RottenTomatoesId);

            movie.ListItem?.SetProperties(movie);
        }
    }

    extension(Validated<MovieRequest> request)
    {
        public Movie ToMovie(Id<Movie> id, MovieKind kind) =>
            new(
                id,
                request.Value.ToTitles(),
                request.Value.Year,
                request.Value.IsWatched,
                request.Value.IsReleased,
                kind)
            {
                ImdbId = ImdbId.Nullable(request.Value.ImdbId),
                TmdbId = TmdbId.Nullable(request.Value.TmdbId),
                RottenTomatoesId = RottenTomatoesId.Nullable(request.Value.RottenTomatoesId)
            };
    }
}
