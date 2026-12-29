namespace Cineaste.Persistence.Configuration.Series;

internal sealed class RegularSeriesTypeConfiguration : IEntityTypeConfiguration<RegularSeries>
{
    private const string TableName = "regular_series";

    public void Configure(EntityTypeBuilder<RegularSeries> regularSeries)
    {
        regularSeries.HasKey(s => s.Id);
        regularSeries.HasTitles("regular_series_titles");

        regularSeries.Property(s => s.WatchStatus)
            .HasMaxLength(20);

        regularSeries.Property(s => s.ReleaseStatus)
            .HasMaxLength(20);

        regularSeries.HasMany(s => s.Seasons)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        regularSeries.Navigation(s => s.Seasons)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        regularSeries.HasMany(s => s.SpecialEpisodes)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        regularSeries.Navigation(s => s.SpecialEpisodes)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        regularSeries.HasOne(s => s.Kind)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        regularSeries.HasImdbId(rs => rs.ImdbId, TableName);
        regularSeries.HasRottenTomatoesId(rs => rs.RottenTomatoesId, TableName);

        regularSeries.HasImdbRating(TableName);
        regularSeries.HasTmdbRating(TableName);

        regularSeries.HasPosterHash(s => s.PosterHash, TableName);

        regularSeries.HasTags(s => s.Tags, "regular_series_tags");
        regularSeries.HasFranchiseItem(s => s.FranchiseItem, fi => fi.RegularSeries);

        regularSeries.Ignore(s => s.StartYear);
        regularSeries.Ignore(s => s.EndYear);
    }
}
