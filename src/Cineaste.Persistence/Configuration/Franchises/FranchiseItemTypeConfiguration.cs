namespace Cineaste.Persistence.Configuration.Franchises;

internal sealed class FranchiseItemTypeConfiguration : IEntityTypeConfiguration<FranchiseItem>
{
    public void Configure(EntityTypeBuilder<FranchiseItem> item)
    {
        item.HasKey(i => i.Id);
        item.ToTable(t => t.HasCheckConstraint("ch_franchise_items_sequence_number_positive", "sequence_number > 0"));

        item.Ignore(fi => fi.AllTitles);
        item.Ignore(fi => fi.Title);
        item.Ignore(fi => fi.OriginalTitle);
    }
}
