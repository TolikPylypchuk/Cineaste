using Cineaste.Identity;
using Cineaste.Persistence.Configuration.Franchises;
using Cineaste.Persistence.Configuration.Identity;
using Cineaste.Persistence.Configuration.Kinds;
using Cineaste.Persistence.Configuration.Lists;
using Cineaste.Persistence.Configuration.Movies;
using Cineaste.Persistence.Configuration.Posters;
using Cineaste.Persistence.Configuration.Series;
using Cineaste.Persistence.Configuration.Tags;
using Cineaste.Persistence.Converters.External;
using Cineaste.Persistence.Entities;

using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Cineaste.Persistence;

public class CineasteDbContext(DbContextOptions<CineasteDbContext> options)
    : IdentityDbContext<
        CineasteUser,
        CineasteRole,
        Id<CineasteUser>,
        CineasteUserClaim,
        CineasteUserRole,
        CineasteUserLogin,
        CineasteRoleClaim,
        CineasteUserToken
    >(options),
    IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys =>
        this.Set<DataProtectionKey>();

    public DbSet<Franchise> Franchises =>
        this.Set<Franchise>();

    public DbSet<FranchiseItem> FranchiseItems =>
        this.Set<FranchiseItem>();

    public DbSet<FranchisePoster> FranchisePosters =>
        this.Set<FranchisePoster>();

    public DbSet<SavedImdbRating> SavedImdbRatings =>
        this.Set<SavedImdbRating>();

    public DbSet<LimitedSeries> LimitedSeries =>
        this.Set<LimitedSeries>();

    public DbSet<LimitedSeriesPoster> LimitedSeriesPosters =>
        this.Set<LimitedSeriesPoster>();

    public DbSet<CineasteList> Lists =>
        this.Set<CineasteList>();

    public DbSet<ListConfiguration> ListConfigurations =>
        this.Set<ListConfiguration>();

    public DbSet<ListItem> ListItems =>
        this.Set<ListItem>();

    public DbSet<MovieKind> MovieKinds =>
        this.Set<MovieKind>();

    public DbSet<MoviePoster> MoviePosters =>
        this.Set<MoviePoster>();

    public DbSet<Movie> Movies =>
        this.Set<Movie>();

    public DbSet<RegularSeries> RegularSeries =>
        this.Set<RegularSeries>();

    public DbSet<RegularSeriesPoster> RegularSeriesPosters =>
        this.Set<RegularSeriesPoster>();

    public DbSet<SeasonPart> SeasonParts =>
        this.Set<SeasonPart>();

    public DbSet<Season> Seasons =>
        this.Set<Season>();

    public DbSet<SeasonPoster> SeasonPosters =>
        this.Set<SeasonPoster>();

    public DbSet<SeriesKind> SeriesKinds =>
        this.Set<SeriesKind>();

    public DbSet<SpecialEpisode> SpecialEpisodes =>
        this.Set<SpecialEpisode>();

    public DbSet<SpecialEpisodePoster> SpecialEpisodePosters =>
        this.Set<SpecialEpisodePoster>();

    public DbSet<Tag> Tags =>
        this.Set<Tag>();

    public DbSet<CineasteUserInvitationCode> UserInvitationCodes =>
        this.Set<CineasteUserInvitationCode>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new KindTypeConfiguration<MovieKind>("movie_kinds"));
        builder.ApplyConfiguration(new KindTypeConfiguration<SeriesKind>("series_kinds"));
        builder.ApplyConfiguration(new TagTypeConfiguration());

        builder.ApplyConfiguration(new FranchiseTypeConfiguration());
        builder.ApplyConfiguration(new FranchiseItemTypeConfiguration());
        builder.ApplyConfiguration(new PosterTypeConfiguration<FranchisePoster>("franchise_posters"));

        builder.ApplyConfiguration(new MovieTypeConfiguration());
        builder.ApplyConfiguration(new PosterTypeConfiguration<MoviePoster>("movie_posters"));

        builder.ApplyConfiguration(new RegularSeriesTypeConfiguration());
        builder.ApplyConfiguration(new PosterTypeConfiguration<RegularSeriesPoster>("regular_series_posters"));

        builder.ApplyConfiguration(new SeasonPartTypeConfiguration());
        builder.ApplyConfiguration(new SeasonTypeConfiguration());
        builder.ApplyConfiguration(new PosterTypeConfiguration<SeasonPoster>("season_posters"));

        builder.ApplyConfiguration(new SpecialEpisodeTypeConfiguration());
        builder.ApplyConfiguration(new PosterTypeConfiguration<SpecialEpisodePoster>("special_episode_posters"));

        builder.ApplyConfiguration(new LimitedSeriesTypeConfiguration());
        builder.ApplyConfiguration(new PosterTypeConfiguration<LimitedSeriesPoster>("limited_series_posters"));

        builder.ApplyConfiguration(new ListConfigurationTypeConfiguration());
        builder.ApplyConfiguration(new CineasteListTypeConfiguration());
        builder.ApplyConfiguration(new ListItemTypeConfiguration());

        builder.ApplyConfiguration(new CineasteUserInvitationCodeTypeConfiguration());

        builder.Entity<CineasteUser>(u =>
        {
            u.ToTable("users");

            u.HasOne<CineasteList>()
                .WithOne()
                .HasForeignKey<CineasteUser>(u => u.ListId)
                .OnDelete(DeleteBehavior.Restrict);

            // These indexes are added explicitly to override their default names
            u.HasIndex(u => u.NormalizedEmail).HasDatabaseName("ix_users_normalized_email");
            u.HasIndex(u => u.NormalizedUserName).IsUnique().HasDatabaseName("ix_users_normalized_user_name");
        });

        builder.Entity<CineasteUserClaim>(c => c.ToTable("user_claims"));
        builder.Entity<CineasteRole>(r => r.ToTable("roles"));
        builder.Entity<CineasteRoleClaim>(c => c.ToTable("role_claims"));
        builder.Entity<CineasteUserRole>(r => r.ToTable("user_roles"));
        builder.Entity<CineasteUserLogin>(l => l.ToTable("user_logins"));
        builder.Entity<CineasteUserToken>(t => t.ToTable("user_tokens"));
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        base.ConfigureConventions(builder);

        this.ConfigureIdConverters(builder);

        builder.Properties<Enum>()
            .HaveConversion<string>();

        builder.Properties<Color>()
            .HaveConversion<ColorConverter>();

        builder.Properties<ImdbId>()
            .HaveConversion<ImdbIdConverter>();

        builder.Properties<TmdbId>()
            .HaveConversion<TmdbIdConverter>();

        builder.Properties<ImdbRating>()
            .HaveConversion<ImdbRatingConverter>();

        builder.Properties<TmdbRating>()
            .HaveConversion<TmdbRatingConverter>();

        builder.Properties<Month>()
            .HaveConversion<MonthConverter>();

        builder.Properties<PosterHash>()
            .HaveConversion<PosterHashConverter>();

        builder.Properties<RottenTomatoesId>()
            .HaveConversion<RottenTomatoesIdConverter>();
    }

    private void ConfigureIdConverters(ModelConfigurationBuilder builder)
    {
        typeof(Entity<>)
            .Assembly
            .GetTypes()
            .Where(type => !type.IsAbstract && type.IsEntityType)
            .ForEach(type => builder
                .Properties(typeof(Id<>).MakeGenericType(type))
                .HaveConversion(typeof(IdConverter<>).MakeGenericType(type)));

        builder.Properties<Id<CineasteUser>>()
            .HaveConversion<IdConverter<CineasteUser>>();

        builder.Properties<Id<CineasteUserInvitationCode>>()
            .HaveConversion<IdConverter<CineasteUserInvitationCode>>();
    }
}

file static class Extensions
{
    extension(Type type)
    {
        public bool IsEntityType =>
            type.BaseType is { } baseType &&
                (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(Entity<>) ||
                    baseType.IsEntityType);
    }
}
