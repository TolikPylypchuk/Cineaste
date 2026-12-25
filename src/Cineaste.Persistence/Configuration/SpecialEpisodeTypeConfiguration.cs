namespace Cineaste.Persistence.Configuration;

internal sealed class SpecialEpisodeTypeConfiguration : IEntityTypeConfiguration<SpecialEpisode>
{
    public void Configure(EntityTypeBuilder<SpecialEpisode> episode)
    {
        episode.HasKey(e => e.Id);
        episode.HasTitles("special_episode_titles");

        episode.HasPosterHash(e => e.PosterHash, "special_episodes");

        episode.ToTable(t => t.HasCheckConstraint("ch_special_episodes_month_valid", "month >= 1 AND month <= 12"));
        episode.ToTable(t => t.HasCheckConstraint("ch_special_episodes_year_positive", "year > 0"));

        episode.Property(e => e.Channel)
            .HasMaxLength(MaxNameLength);

        episode.ToTable(t => t.HasCheckConstraint("ch_special_episodes_channel_not_empty", "channel <> ''"));
        episode.ToTable(t => t.HasCheckConstraint(
            "ch_special_episodes_sequence_number_positive", "sequence_number > 0"));

        episode.Property(e => e.RottenTomatoesId)
            .HasMaxLength(MaxExternalIdLength);

        episode.ComplexProperty(
            e => e.TmdbSpecialEpisode,
            tse =>
            {
                tse.Property(t => t.SeasonNumber).HasColumnName("tmdb_season_number");
                tse.Property(t => t.EpisodeNumber).HasColumnName("tmdb_episode_number");
            });

        episode.ToTable(t =>
        {
            t.HasCheckConstraint("ch_special_episodes_tmdb_season_number", "tmdb_season_number >= 0");
            t.HasCheckConstraint("ch_special_episodes_tmdb_episode_number", "tmdb_episode_number > 0");
        });

        episode.HasTmdbRating("special_episodes");
    }
}
