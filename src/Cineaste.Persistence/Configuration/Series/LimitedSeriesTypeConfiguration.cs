namespace Cineaste.Persistence.Configuration.Series;

internal sealed class LimitedSeriesTypeConfiguration : IEntityTypeConfiguration<LimitedSeries>
{
    private const string TableName = "limited_series";

    public void Configure(EntityTypeBuilder<LimitedSeries> limitedSeries)
    {
        limitedSeries.HasKey(ls => ls.Id);

        limitedSeries.HasTitles("limited_series_titles");

        limitedSeries.Property(ls => ls.WatchStatus)
            .HasMaxLength(20);

        limitedSeries.Property(ls => ls.ReleaseStatus)
            .HasMaxLength(20);

        limitedSeries.Property(ls => ls.Network)
            .HasMaxLength(MaxNameLength);

        limitedSeries.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_network_not_empty", "network <> ''"));

        limitedSeries.HasImdbId(ls => ls.ImdbId, TableName);
        limitedSeries.HasRottenTomatoesId(ls => ls.RottenTomatoesId, TableName);

        limitedSeries.Property(ls => ls.RottenTomatoesSubId)
            .HasMaxLength(MaxExternalIdLength);

        limitedSeries.ToTable(t => t.HasCheckConstraint(
            $"ch_{TableName}_rotten_tomatoes_sub_id_valid",
            $"rotten_tomatoes_sub_id ~ '{RottenTomatoesIdRegexPattern}'"));

        limitedSeries.HasImdbRating(TableName);
        limitedSeries.HasTmdbRating(TableName);

        limitedSeries.HasReleasePeriod(ls => ls.Period, TableName);
        limitedSeries.HasPosterHash(ls => ls.PosterHash, TableName);

        limitedSeries.HasTags(ls => ls.Tags, "limited_series_tags");
        limitedSeries.HasFranchiseItem(ls => ls.FranchiseItem, fi => fi.LimitedSeries);
    }
}
