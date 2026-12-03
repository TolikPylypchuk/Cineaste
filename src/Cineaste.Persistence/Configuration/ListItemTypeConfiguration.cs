namespace Cineaste.Persistence.Configuration;

internal sealed class ListItemTypeConfiguration : IEntityTypeConfiguration<ListItem>
{
    public void Configure(EntityTypeBuilder<ListItem> item)
    {
        item.HasKey(i => i.Id);

        item.ToTable(t => t.HasCheckConstraint("ch_list_items_sequence_number_non_negative", "sequence_number >= 0"));

        item.HasOne(i => i.List)
            .WithMany(l => l.Items)
            .HasForeignKey(Extensions.ListId);

        item.HasOne(i => i.Movie)
            .WithOne(m => m.ListItem)
            .HasForeignKey<ListItem>("MovieId");

        item.HasOne(i => i.Series)
            .WithOne(s => s.ListItem)
            .HasForeignKey<ListItem>("SeriesId");

        item.HasOne(i => i.LimitedSeries)
            .WithOne(ls => ls.ListItem)
            .HasForeignKey<ListItem>("LimitedSeriesId");

        item.HasOne(i => i.Franchise)
            .WithOne(f => f.ListItem)
            .HasForeignKey<ListItem>("FranchiseId");

        item.HasIndex(i => i.SequenceNumber);

        item.HasColor(i => i.ActiveColor, "list_items", "active_color");
    }
}
