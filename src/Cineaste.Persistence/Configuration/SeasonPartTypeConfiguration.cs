namespace Cineaste.Persistence.Configuration;

internal sealed class SeasonPartTypeConfiguration : IEntityTypeConfiguration<SeasonPart>
{
    public void Configure(EntityTypeBuilder<SeasonPart> seasonPart)
    {
        seasonPart.HasKey(p => p.Id);

        seasonPart.Property(p => p.RottenTomatoesId)
            .HasMaxLength(MaxExternalIdLength);

        seasonPart.HasReleasePeriod(p => p.Period, "season_parts");
        seasonPart.HasPosterHash(p => p.PosterHash, "season_parts");
    }
}
