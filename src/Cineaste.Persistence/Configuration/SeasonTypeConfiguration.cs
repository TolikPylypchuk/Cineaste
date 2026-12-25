namespace Cineaste.Persistence.Configuration;

internal sealed class SeasonTypeConfiguration : IEntityTypeConfiguration<Season>
{
    public void Configure(EntityTypeBuilder<Season> season)
    {
        season.HasKey(s => s.Id);

        season.HasTitles("season_titles");

        season.Property(s => s.WatchStatus)
            .HasMaxLength(20);

        season.Property(s => s.ReleaseStatus)
            .HasMaxLength(20);

        season.Property(s => s.Channel)
            .HasMaxLength(MaxNameLength);

        season.ToTable(t => t.HasCheckConstraint("ch_seasons_channel_not_empty", "channel <> ''"));
        season.ToTable(t => t.HasCheckConstraint("ch_seasons_sequence_number_positive", "sequence_number > 0"));

        season.HasTmdbRating("seasons");

        season.HasMany(s => s.Parts)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        season.Navigation(s => s.Parts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        season.Ignore(s => s.StartYear);
        season.Ignore(s => s.EndYear);
    }
}
