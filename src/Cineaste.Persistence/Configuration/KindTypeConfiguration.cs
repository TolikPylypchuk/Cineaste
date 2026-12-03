using System.Linq.Expressions;

namespace Cineaste.Persistence.Configuration;

internal sealed class KindTypeConfiguration<TKind>(string tableName) : IEntityTypeConfiguration<TKind>
    where TKind : Kind<TKind>
{
    public void Configure(EntityTypeBuilder<TKind> kind)
    {
        kind.HasKey(k => k.Id);
        kind.HasListId();

        kind.Property(k => k.Name)
            .HasMaxLength(MaxNameLength);

        kind.HasColor(k => k.WatchedColor, tableName, "watched_color");
        kind.HasColor(k => k.NotWatchedColor, tableName, "not_watched_color");
        kind.HasColor(k => k.NotReleasedColor, tableName, "not_released_color");

        kind.HasIndex(nameof(Kind<>.Name), Extensions.ListId).IsUnique();
        kind.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_name_not_empty", "name <> ''"));
    }
}
