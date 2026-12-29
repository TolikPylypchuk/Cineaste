namespace Cineaste.Persistence.Configuration.Series;

internal sealed class SpecialEpisodeTypeConfiguration : IEntityTypeConfiguration<SpecialEpisode>
{
    private const string TableName = "special_episodes";

    public void Configure(EntityTypeBuilder<SpecialEpisode> episode)
    {
        episode.HasKey(e => e.Id);
        episode.HasTitles("special_episode_titles");

        episode.HasPosterHash(e => e.PosterHash, TableName);

        episode.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_month_valid", "month >= 1 AND month <= 12"));
        episode.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_year_positive", "year > 0"));

        episode.Property(e => e.Network)
            .HasMaxLength(MaxNameLength);

        episode.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_network_not_empty", "network <> ''"));
        episode.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_sequence_number_positive", "sequence_number > 0"));

        episode.HasRottenTomatoesId(e => e.RottenTomatoesId, TableName);

        episode.ComplexProperty(
            e => e.TmdbSpecialEpisode,
            tse =>
            {
                tse.Property(t => t.SeasonNumber).HasColumnName("tmdb_season_number");
                tse.Property(t => t.EpisodeNumber).HasColumnName("tmdb_episode_number");
            });

        episode.ToTable(t =>
        {
            t.HasCheckConstraint($"ch_{TableName}_tmdb_season_number", "tmdb_season_number >= 0");
            t.HasCheckConstraint($"ch_{TableName}_tmdb_episode_number", "tmdb_episode_number > 0");
        });

        episode.HasTmdbRating(TableName);
    }
}
