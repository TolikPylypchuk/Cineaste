namespace Cineaste.Persistence.Configuration.Series;

internal sealed class SeasonTypeConfiguration : IEntityTypeConfiguration<Season>
{
    private const string TableName = "seasons";

    public void Configure(EntityTypeBuilder<Season> season)
    {
        season.HasKey(s => s.Id);

        season.HasTitles("season_titles");

        season.Property(s => s.WatchStatus)
            .HasMaxLength(20);

        season.Property(s => s.ReleaseStatus)
            .HasMaxLength(20);

        season.Property(s => s.Network)
            .HasMaxLength(MaxNameLength);

        season.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_network_not_empty", "network <> ''"));
        season.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_sequence_number_positive", "sequence_number > 0"));

        season.HasTmdbRating(TableName);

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
