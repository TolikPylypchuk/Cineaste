using Cineaste.Persistence.Entities;

namespace Cineaste.Persistence.Configuration.External;

internal sealed class SavedImdbRatingTypeConfiguration : IEntityTypeConfiguration<SavedImdbRating>
{
    private const string TableName = "saved_imdb_ratings";

    public void Configure(EntityTypeBuilder<SavedImdbRating> imdbRating)
    {
        imdbRating.HasKey(i => i.Id);

        imdbRating.Property(m => m.Id)
            .HasMaxLength(MaxExternalIdLength);

        imdbRating.HasImdbId(r => r.Id, TableName, "id");
        imdbRating.HasRating(TableName, "rating");

        imdbRating.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_vote_count_positive", "vote_count > 0"));
    }
}
