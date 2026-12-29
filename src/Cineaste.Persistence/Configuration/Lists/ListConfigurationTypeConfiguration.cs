using System.Globalization;

namespace Cineaste.Persistence.Configuration.Lists;

internal sealed class ListConfigurationTypeConfiguration : IEntityTypeConfiguration<ListConfiguration>
{
    public void Configure(EntityTypeBuilder<ListConfiguration> config)
    {
        config.HasKey(c => c.Id);

        config.Property(c => c.Culture)
            .HasMaxLength(CultureInfo.GetCultures(CultureTypes.AllCultures).Max(c => c.Name.Length))
            .HasConversion(culture => culture.ToString(), code => CultureInfo.GetCultureInfo(code));

        config.Property(c => c.DefaultSeasonTitle)
            .HasMaxLength(MaxNameLength);

        config.Property(c => c.DefaultSeasonOriginalTitle)
            .HasMaxLength(MaxNameLength);

        config.OwnsOne(
            c => c.SortingConfiguration,
            sorting =>
            {
                sorting.Property(s => s.FirstSortOrder)
                    .HasColumnName("first_sort_order")
                    .HasMaxLength(25);

                sorting.Property(s => s.SecondSortOrder)
                    .HasColumnName("second_sort_order")
                    .HasMaxLength(25);

                sorting.Property(s => s.SortDirection)
                    .HasColumnName("sort_direction")
                    .HasMaxLength(10);
            });
    }
}
