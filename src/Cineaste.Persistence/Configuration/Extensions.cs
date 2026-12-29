using System.Linq.Expressions;

namespace Cineaste.Persistence.Configuration;

internal static class Extensions
{
    internal const string ListId = nameof(ListId);

    extension<T>(EntityTypeBuilder<T> builder) where T : class
    {
        public void HasImdbId(Expression<Func<T, ImdbId?>> propertyExpression, string tableName) =>
            builder.HasImdbId(propertyExpression, tableName, "imdb_id");

        public void HasImdbId(Expression<Func<T, ImdbId?>> propertyExpression, string tableName, string columnName)
        {
            builder.Property(propertyExpression)
                .HasMaxLength(MaxExternalIdLength);

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_{columnName}_valid", $"{columnName} ~ '{ImdbIdRegexPattern}'"));
        }

        public void HasRottenTomatoesId(Expression<Func<T, RottenTomatoesId?>> propertyExpression, string tableName) =>
            builder.HasRottenTomatoesId(propertyExpression, tableName, "rotten_tomatoes_id");

        public void HasRottenTomatoesId(
            Expression<Func<T, RottenTomatoesId?>> propertyExpression,
            string tableName,
            string columnName)
        {
            builder.Property(propertyExpression)
                .HasMaxLength(MaxExternalIdLength);

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_{columnName}_valid", $"{columnName} ~ '{RottenTomatoesIdRegexPattern}'"));
        }

        public void HasImdbRating(string tableName) =>
            builder.HasRating(tableName, "imdb_rating");

        public void HasTmdbRating(string tableName) =>
            builder.HasRating(tableName, "tmdb_rating");

        public void HasRating(string tableName, string columnName) =>
            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_{columnName}_valid", $"{columnName} >= 0.0 AND {columnName} <= 10.0"));
    }

    extension<T>(EntityTypeBuilder<T> builder) where T : Entity<T>
    {
        public void HasTags(Expression<Func<T, IEnumerable<TagContainer>?>> tags, string tableName) =>
            builder.OwnsMany(
                tags,
                tag =>
                {
                    tag.ToTable(tableName);
                    tag.HasOne(t => t.Tag)
                        .WithMany();
                })
                .UsePropertyAccessMode(PropertyAccessMode.Field);

        public void HasFranchiseItem(
            Expression<Func<T, FranchiseItem?>> item,
            Expression<Func<FranchiseItem, T?>> entity)
        {
            const string franchiseItemId = "FranchiseItemId";

            builder.HasOne(item)
                .WithOne(entity)
                .HasForeignKey<T>(franchiseItemId);
        }

        public void HasListId() =>
            builder.Property<Id<CineasteList>>(ListId);

        public void HasReleasePeriod(Expression<Func<T, ReleasePeriod>> periodProperty, string tableName)
        {
            builder.ComplexProperty(periodProperty, p =>
            {
                p.Property(p => p.StartMonth).HasColumnName("start_month");
                p.Property(p => p.StartYear).HasColumnName("start_year");
                p.Property(p => p.EndMonth).HasColumnName("end_month");
                p.Property(p => p.EndYear).HasColumnName("end_year");
                p.Property(p => p.IsSingleDayRelease).HasColumnName("is_single_day_release");
                p.Property(p => p.EpisodeCount).HasColumnName("episode_count");
            });

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_start_month_valid", "start_month >= 1 AND start_month <= 12"));

            builder.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_start_year_positive", "start_year > 0"));

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_end_month_valid", "end_month >= 1 AND end_month <= 12"));

            builder.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_end_year_positive", "end_year > 0"));

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_period_valid",
                "make_date(start_year, start_month, 1) <= make_date(end_year, end_month, 1)"));

            builder.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_episode_count_positive", "episode_count > 0"));
        }

        public void HasPosterHash(Expression<Func<T, PosterHash?>> posterHashProperty, string tableName)
        {
            builder.Property(posterHashProperty)
                .HasMaxLength(PosterHash.Length)
                .IsFixedLength();

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_poster_hash_valid", $"poster_hash ~ '{PosterHash.RegexPattern}'"));
        }

        public void HasColor(Expression<Func<T, Color?>> propertyExpression, string tableName, string columnName)
        {
            builder.Property(propertyExpression)
                .HasMaxLength(ColorLength)
                .IsFixedLength();

            builder.ToTable(t => t.HasCheckConstraint(
                $"ch_{tableName}_{columnName}_valid", $"{columnName} ~ '{ColorHexRegexPattern}'"));
        }
    }

    extension<T>(EntityTypeBuilder<T> builder) where T : TitledEntity<T>
    {
        public void HasTitles(string tableName)
        {
            builder.OwnsMany(
                e => e.AllTitles,
                title =>
                {
                    title.ToTable(tableName);
                    title.Property(t => t.Name).HasMaxLength(MaxNameLength);
                    title.Property(t => t.SequenceNumber);
                    title.Property(t => t.IsOriginal);

                    title.ToTable(t => t.HasCheckConstraint($"ch_{tableName}_name_not_empty", "name <> ''"));
                    title.ToTable(t =>
                        t.HasCheckConstraint($"ch_{tableName}_sequence_number_positive", "sequence_number > 0"));
                })
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Ignore(e => e.Titles);
            builder.Ignore(e => e.OriginalTitles);
            builder.Ignore(e => e.Title);
            builder.Ignore(e => e.OriginalTitle);
        }
    }

    extension(EntityTypeBuilder<CineasteList> list)
    {
        public void HasManyToOne<T>(Expression<Func<CineasteList, IEnumerable<T>?>> items)
            where T : Entity<T>
        {
            list.HasMany(items)
                .WithOne()
                .HasForeignKey(ListId);

            list.Navigation(items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
