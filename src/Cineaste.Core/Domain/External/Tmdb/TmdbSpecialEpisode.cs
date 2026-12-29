namespace Cineaste.Core.Domain.External.Tmdb;

public readonly record struct TmdbSpecialEpisode
{
    public int SeasonNumber { get; }
    public int EpisodeNumber { get; }

    public TmdbSpecialEpisode(int seasonNumber, int episodeNumber)
    {
        this.SeasonNumber = seasonNumber >= 0
            ? seasonNumber
            : throw new ArgumentOutOfRangeException(nameof(seasonNumber));

        this.EpisodeNumber = episodeNumber > 0
            ? episodeNumber
            : throw new ArgumentOutOfRangeException(nameof(episodeNumber));
    }

    [return: NotNullIfNotNull(nameof(seasonNumber))]
    [return: NotNullIfNotNull(nameof(episodeNumber))]
    public static TmdbSpecialEpisode? Nullable(int? seasonNumber, int? episodeNumber) =>
        seasonNumber.HasValue && episodeNumber.HasValue ? new(seasonNumber.Value, episodeNumber.Value) : null;
}
