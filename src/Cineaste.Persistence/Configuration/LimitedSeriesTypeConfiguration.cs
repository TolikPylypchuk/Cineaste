namespace Cineaste.Persistence.Configuration;

internal sealed class LimitedSeriesTypeConfiguration : IEntityTypeConfiguration<LimitedSeries>
{
    public void Configure(EntityTypeBuilder<LimitedSeries> limitedSeries)
    {
        limitedSeries.HasKey(ls => ls.Id);

        limitedSeries.HasTitles("limited_series_titles");

        limitedSeries.HasReleasePeriod(ls => ls.Period, "limited_series");

        limitedSeries.Property(ls => ls.PosterHash)
            .IsFixedLength();

        limitedSeries.HasTags(ls => ls.Tags, "limited_series_tags");
        limitedSeries.HasFranchiseItem(ls => ls.FranchiseItem, fi => fi.LimitedSeries);
    }
}
