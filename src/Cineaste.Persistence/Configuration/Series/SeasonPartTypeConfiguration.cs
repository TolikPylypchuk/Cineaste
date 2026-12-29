namespace Cineaste.Persistence.Configuration.Series;

internal sealed class SeasonPartTypeConfiguration : IEntityTypeConfiguration<SeasonPart>
{
    private const string TableName = "season_parts";

    public void Configure(EntityTypeBuilder<SeasonPart> seasonPart)
    {
        seasonPart.HasKey(p => p.Id);

        seasonPart.HasRottenTomatoesId(p => p.RottenTomatoesId, TableName);
        seasonPart.HasReleasePeriod(p => p.Period, TableName);
        seasonPart.HasPosterHash(p => p.PosterHash, TableName);
    }
}
