namespace Cineaste.Persistence.Configuration.Lists;

internal sealed class ListItemTypeConfiguration : IEntityTypeConfiguration<ListItem>
{
    private const string TableName = "list_items";

    public void Configure(EntityTypeBuilder<ListItem> item)
    {
        item.HasKey(i => i.Id);

        item.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_sequence_number_non_negative", "sequence_number >= 0"));

        item.HasOne(i => i.List)
            .WithMany(l => l.Items)
            .HasForeignKey(Extensions.ListId);

        item.HasOne(i => i.Movie)
            .WithOne(m => m.ListItem)
            .HasForeignKey<ListItem>("MovieId");

        item.HasOne(i => i.RegularSeries)
            .WithOne(s => s.ListItem)
            .HasForeignKey<ListItem>("SeriesId");

        item.HasOne(i => i.LimitedSeries)
            .WithOne(ls => ls.ListItem)
            .HasForeignKey<ListItem>("LimitedSeriesId");

        item.HasOne(i => i.Franchise)
            .WithOne(f => f.ListItem)
            .HasForeignKey<ListItem>("FranchiseId");

        item.HasIndex(i => i.SequenceNumber);

        item.HasColor(i => i.ActiveColor, TableName, "active_color");
    }
}
