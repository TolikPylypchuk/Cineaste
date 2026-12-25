namespace Cineaste.Persistence.Configuration;

internal sealed class LimitedSeriesTypeConfiguration : IEntityTypeConfiguration<LimitedSeries>
{
    public void Configure(EntityTypeBuilder<LimitedSeries> limitedSeries)
    {
        limitedSeries.HasKey(ls => ls.Id);

        limitedSeries.HasTitles("limited_series_titles");

        limitedSeries.Property(ls => ls.WatchStatus)
            .HasMaxLength(20);

        limitedSeries.Property(ls => ls.ReleaseStatus)
            .HasMaxLength(20);

        limitedSeries.Property(ls => ls.Channel)
            .HasMaxLength(MaxNameLength);

        limitedSeries.ToTable(t => t.HasCheckConstraint("ch_limited_series_channel_not_empty", "channel <> ''"));
        
        limitedSeries.Property(ls => ls.ImdbId)
            .HasMaxLength(MaxExternalIdLength);

        limitedSeries.Property(ls => ls.RottenTomatoesId)
            .HasMaxLength(MaxExternalIdLength);

        limitedSeries.Property(ls => ls.RottenTomatoesSubId)
            .HasMaxLength(MaxExternalIdLength);

        limitedSeries.HasImdbRating("limited_series");
        limitedSeries.HasTmdbRating("limited_series");

        limitedSeries.HasReleasePeriod(ls => ls.Period, "limited_series");
        limitedSeries.HasPosterHash(ls => ls.PosterHash, "limited_series");

        limitedSeries.HasTags(ls => ls.Tags, "limited_series_tags");
        limitedSeries.HasFranchiseItem(ls => ls.FranchiseItem, fi => fi.LimitedSeries);
    }
}
