using Cineaste.Core.Domain.Posters;

namespace Cineaste.Persistence.Configuration.Posters;

internal sealed class PosterTypeConfiguration<TPoster>(string tableName) : IEntityTypeConfiguration<TPoster>
    where TPoster : Poster<TPoster>
{
    public void Configure(EntityTypeBuilder<TPoster> poster)
    {
        poster.HasKey(p => p.Id);

        poster.Property(p => p.ContentType)
            .HasMaxLength(50);

        poster.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_data_not_empty", "length(data) > 0"));
        poster.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_content_type_not_empty", "content_type <> ''"));
    }
}
