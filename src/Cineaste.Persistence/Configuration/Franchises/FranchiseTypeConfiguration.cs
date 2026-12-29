namespace Cineaste.Persistence.Configuration.Franchises;

internal sealed class FranchiseTypeConfiguration : IEntityTypeConfiguration<Franchise>
{
    public void Configure(EntityTypeBuilder<Franchise> franchise)
    {
        franchise.HasKey(f => f.Id);
        franchise.HasTitles("franchise_titles");

        franchise.HasMany(f => f.Children)
            .WithOne(item => item.ParentFranchise)
            .OnDelete(DeleteBehavior.Cascade);

        franchise.Navigation(f => f.Children)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        franchise.HasFranchiseItem(f => f.FranchiseItem, fi => fi.Franchise);

        franchise.HasOne(f => f.MovieKind)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        franchise.HasOne(f => f.SeriesKind)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        franchise.Property(f => f.KindSource)
            .HasMaxLength(10);

        franchise.HasPosterHash(f => f.PosterHash, "franchises");
    }
}
