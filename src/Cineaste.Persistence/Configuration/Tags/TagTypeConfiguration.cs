namespace Cineaste.Persistence.Configuration.Tags;

internal sealed class TagTypeConfiguration : IEntityTypeConfiguration<Tag>
{
    private const string TableName = "tags";

    public void Configure(EntityTypeBuilder<Tag> tag)
    {
        tag.HasKey(t => t.Id);

        tag.Property(t => t.Name)
            .HasMaxLength(MaxNameLength);

        tag.Property(t => t.Category)
            .HasMaxLength(MaxNameLength);

        tag.HasIndex(t => new { t.Name, t.Category }).IsUnique();

        tag.Property(t => t.Category)
            .HasConversion(category => category.Name, name => new TagCategory(name));

        tag.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_tag_name_not_empty", "name <> ''"));
        tag.ToTable(t => t.HasCheckConstraint($"ch_{TableName}_tag_category_not_empty", "category <> ''"));

        tag.Property(t => t.Description)
            .HasMaxLength(MaxNameLength);

        tag.HasColor(t => t.Color, TableName, "color");

        tag.HasMany(t => t.ImpliedTags)
            .WithMany(t => t.ImplyingTags)
            .UsingEntity<Dictionary<string, object>>(
                "Cineaste.Core.Domain.TagImplication",
                i => i.HasOne<Tag>().WithMany().HasForeignKey("ImpliedTagId"),
                i => i.HasOne<Tag>().WithMany().HasForeignKey("ImplyingTagId"),
                i => i.ToTable("tag_implications"));

        tag.Navigation(t => t.ImpliedTags)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        tag.Navigation(t => t.ImplyingTags)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
