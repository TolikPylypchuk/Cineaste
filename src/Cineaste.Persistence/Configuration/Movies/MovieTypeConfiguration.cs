namespace Cineaste.Persistence.Configuration.Movies;

internal sealed class MovieTypeConfiguration : IEntityTypeConfiguration<Movie>
{
    private const string TableName = "movies";

    public void Configure(EntityTypeBuilder<Movie> movie)
    {
        movie.HasKey(m => m.Id);

        movie.HasTitles("movie_titles");

        movie.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_year_positive", "year > 0"));

        movie.HasOne(m => m.Kind)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        movie.HasImdbId(m => m.ImdbId, TableName);
        movie.HasRottenTomatoesId(m => m.RottenTomatoesId, TableName);

        movie.HasImdbRating(TableName);
        movie.HasTmdbRating(TableName);

        movie.HasPosterHash(m => m.PosterHash, TableName);

        movie.HasTags(m => m.Tags, "movie_tags");
        movie.HasFranchiseItem(m => m.FranchiseItem, fi => fi.Movie);
    }
}
