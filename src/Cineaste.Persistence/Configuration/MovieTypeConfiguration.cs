namespace Cineaste.Persistence.Configuration;

internal sealed class MovieTypeConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> movie)
    {
        movie.HasKey(m => m.Id);

        movie.HasTitles("movie_titles");

        movie.ToTable(t => t.HasCheckConstraint("ch_movies_year_positive", "year > 0"));

        movie.HasOne(m => m.Kind)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        movie.Property(m => m.ImdbId)
            .HasMaxLength(MaxExternalIdLength);

        movie.Property(m => m.RottenTomatoesId)
            .HasMaxLength(MaxExternalIdLength);

        movie.HasImdbRating("movies");
        movie.HasTmdbRating("movies");

        movie.HasPosterHash(m => m.PosterHash, "movies");

        movie.HasTags(m => m.Tags, "movie_tags");
        movie.HasFranchiseItem(m => m.FranchiseItem, fi => fi.Movie);
    }
}
