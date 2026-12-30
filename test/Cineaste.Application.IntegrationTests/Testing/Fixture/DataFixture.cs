using System.Globalization;

using Cineaste.Application.External.Imdb;
using Cineaste.Application.External.Tmdb;
using Cineaste.Application.Posters;
using Cineaste.Core.Domain.External.Imdb;
using Cineaste.Shared.Models.Posters;

using Microsoft.EntityFrameworkCore;

namespace Cineaste.Application.Testing.Fixture;

public sealed class DataFixture : IAsyncLifetime
{
    public static readonly byte[] PosterData = Convert.FromHexString(
        "ffd8ffe000104a46494600010101004800480000ffdb004300030202020202030202020303030304060404040404080606050609080a" +
        "0a090809090a0c0f0c0a0b0e0b09090d110d0e0f101011100a0c12131210130f101010ffc9000b080001000101011100ffcc00060010" +
        "1005ffda0008010100003f00d2cf20ffd9");

    public const string PosterType = "image/jpeg";

    private readonly DbFixture db;

    private readonly CineasteList list;
    private readonly MovieKind movieKind;
    private readonly SeriesKind seriesKind;

    public DataFixture(DbFixture dbFixture)
    {
        this.db = dbFixture;

        this.list = this.CreateList();
        this.movieKind = this.CreateMovieKind(this.list);
        this.seriesKind = this.CreateSeriesKind(this.list);

        this.PosterProvider = Substitute.For<IPosterProvider>();
        this.PosterUrlProvider = Substitute.For<IPosterUrlProvider>();

        this.ImdbRatingUpdater = Substitute.For<IImdbRatingUpdater>();
        this.TmdbRatingUpdater = Substitute.For<ITmdbRatingUpdater>();

        this.ImdbRatingUpdater.UpdateImdbRating(Arg.Any<IImdbEntity>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        this.TmdbRatingUpdater.UpdateTmdbRating(Arg.Any<Movie>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        this.TmdbRatingUpdater.UpdateTmdbRating(Arg.Any<RegularSeries>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        this.TmdbRatingUpdater.UpdateTmdbRating(Arg.Any<LimitedSeries>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
    }

    public IPosterProvider PosterProvider { get; private set; }
    public IPosterUrlProvider PosterUrlProvider { get; private set; }

    public IImdbRatingUpdater ImdbRatingUpdater { get; private set; }
    public ITmdbRatingUpdater TmdbRatingUpdater { get; private set; }

    public Id<CineasteList> ListId => this.list.Id;
    public Id<MovieKind> MovieKindId => this.movieKind.Id;
    public Id<SeriesKind> SeriesKindId => this.seriesKind.Id;

    public async ValueTask InitializeAsync()
    {
        var dbContext = this.CreateDbContext();

        dbContext.MovieKinds.Add(this.movieKind);
        dbContext.SeriesKinds.Add(this.seriesKind);
        dbContext.Lists.Add(this.list);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync() =>
        ValueTask.CompletedTask;

    public CineasteDbContext CreateDbContext() =>
        this.db.CreateDbContext();

    public Task<CineasteList> GetList(CineasteDbContext dbContext) =>
        dbContext.Lists
            .Where(list => list.Id == this.list.Id)
            .Include(list => list.Configuration)
            .Include(list => list.Items)
            .Include(list => list.MovieKinds)
            .Include(list => list.SeriesKinds)
            .SingleAsync();

    public Task<MovieKind> GetMovieKind(CineasteDbContext dbContext) =>
        dbContext.MovieKinds.Where(kind => kind.Id == this.movieKind.Id).SingleAsync();

    public Task<SeriesKind> GetSeriesKind(CineasteDbContext dbContext) =>
        dbContext.SeriesKinds.Where(kind => kind.Id == this.seriesKind.Id).SingleAsync();

    public CineasteList CreateList() =>
        new(
            Id.Create<CineasteList>(),
            new ListConfiguration(
                Id.Create<ListConfiguration>(),
                CultureInfo.InvariantCulture,
                "Season #",
                "Season #",
                ListSortingConfiguration.CreateDefault()));

    public async Task<Movie> CreateMovie(CineasteDbContext dbContext) =>
        await this.CreateMovie(dbContext, await this.GetMovieKind(dbContext));

    public async Task<Movie> CreateMovie(CineasteDbContext dbContext, MovieKind kind)
    {
        var list = await this.GetList(dbContext);

        var movie = new Movie(Id.Create<Movie>(), this.CreateTitles(), 2000, true, true, kind);
        list.AddMovie(movie);
        list.SortItems();

        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return movie;
    }

    public async Task<RegularSeries> CreateRegularSeries(
        CineasteDbContext dbContext,
        int numSeasons = 2,
        int numParts = 1,
        int numSpecialEpisodes = 1) =>
        await this.CreateRegularSeries(
            dbContext, await this.GetSeriesKind(dbContext), numSeasons, numParts, numSpecialEpisodes);

    public async Task<RegularSeries> CreateRegularSeries(
        CineasteDbContext dbContext,
        SeriesKind kind,
        int numSeasons = 2,
        int numParts = 1,
        int numSpecialEpisodes = 1)
    {
        var list = await this.GetList(dbContext);

        var seasons = Enumerable.Range(1, numSeasons)
            .Select(num => this.CreateSeason(num * numParts, numParts))
            .ToArray();

        var specialEpisodes = Enumerable.Range(1, numSpecialEpisodes)
            .Select(num => this.CreateSpecialEpisode(num + numSeasons * numParts))
            .ToArray();

        var regularSeries = new RegularSeries(
            Id.Create<RegularSeries>(),
            this.CreateTitles(),
            seasons,
            specialEpisodes,
            SeriesWatchStatus.NotWatched,
            SeriesReleaseStatus.Finished,
            kind);

        list.AddRegularSeries(regularSeries);
        list.SortItems();

        dbContext.RegularSeries.Add(regularSeries);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return regularSeries;
    }

    public Season CreateSeason(int num, int numParts) =>
        new(
            Id.Create<Season>(),
            [new($"Season {num}", 1, false), new($"Season {num}", 1, true)],
            SeasonWatchStatus.NotWatched,
            SeasonReleaseStatus.Finished,
            "Test",
            num,
            Enumerable.Range(num, numParts)
                .Select(year => new SeasonPart(
                    Id.Create<SeasonPart>(), new(Month.January, 2000 + year, Month.February, 2000 + year, false, 10)))
                .ToImmutableList());

    public SpecialEpisode CreateSpecialEpisode(int num) =>
        new(Id.Create<SpecialEpisode>(), this.CreateTitles(), Month.January, 2000 + num, false, true, "Test", num);

    public async Task<LimitedSeries> CreateLimitedSeries(CineasteDbContext dbContext) =>
        await this.CreateLimitedSeries(dbContext, await this.GetSeriesKind(dbContext));

    public async Task<LimitedSeries> CreateLimitedSeries(CineasteDbContext dbContext, SeriesKind kind)
    {
        var list = await this.GetList(dbContext);

        var limitedSeries = new LimitedSeries(
            Id.Create<LimitedSeries>(),
            this.CreateTitles(),
            new(Month.January, 2000, Month.February, 2000, false, 10),
            SeriesWatchStatus.NotWatched,
            SeriesReleaseStatus.Finished,
            "Test",
            kind);

        list.AddLimitedSeries(limitedSeries);
        list.SortItems();

        dbContext.LimitedSeries.Add(limitedSeries);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return limitedSeries;
    }

    public async Task<Franchise> CreateFranchise(CineasteDbContext dbContext) =>
        await this.CreateFranchise(dbContext, await this.GetMovieKind(dbContext));

    public async Task<Franchise> CreateFranchise(CineasteDbContext dbContext, MovieKind movieKind)
    {
        var list = await this.GetList(dbContext);

        var franchise = new Franchise(
            Id.Create<Franchise>(),
            this.CreateTitles(),
            movieKind,
            await this.GetSeriesKind(dbContext),
            FranchiseKindSource.Movie,
            showTitles: true,
            isLooselyConnected: false,
            continueNumbering: false);

        list.AddFranchise(franchise);
        list.SortItems();

        dbContext.Franchises.Add(franchise);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return franchise;
    }

    public async Task<Franchise> CreateFranchise(CineasteDbContext dbContext, SeriesKind seriesKind)
    {
        var list = await this.GetList(dbContext);

        var franchise = new Franchise(
            Id.Create<Franchise>(),
            this.CreateTitles(),
            await this.GetMovieKind(dbContext),
            seriesKind,
            FranchiseKindSource.Series,
            showTitles: true,
            isLooselyConnected: false,
            continueNumbering: false);

        list.AddFranchise(franchise);
        list.SortItems();

        dbContext.Franchises.Add(franchise);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return franchise;
    }

    public IEnumerable<Title> CreateTitles() =>
        [new("Test", 1, false), new("Original Test", 1, true)];

    public MovieKind CreateMovieKind(CineasteList list)
    {
        var black = new Color("#000000");
        var kind = new MovieKind(Id.Create<MovieKind>(), "Test Kind", black, black, black);

        list.AddMovieKind(kind);

        return kind;
    }

    public SeriesKind CreateSeriesKind(CineasteList list)
    {
        var black = new Color("#000000");
        var kind = new SeriesKind(Id.Create<SeriesKind>(), "Test Kind", black, black, black);

        list.AddSeriesKind(kind);

        return kind;
    }

    public async Task<MoviePoster> CreateMoviePoster(Movie movie, CineasteDbContext dbContext)
    {
        var poster = new MoviePoster(Id.Create<MoviePoster>(), movie, PosterData, PosterType);

        dbContext.MoviePosters.Add(poster);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return poster;
    }

    public async Task<RegularSeriesPoster> CreateRegularSeriesPoster(RegularSeries series, CineasteDbContext dbContext)
    {
        var poster = new RegularSeriesPoster(Id.Create<RegularSeriesPoster>(), series, PosterData, PosterType);

        dbContext.RegularSeriesPosters.Add(poster);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return poster;
    }

    public async Task<SeasonPoster> CreateSeasonPoster(SeasonPart part, CineasteDbContext dbContext)
    {
        var poster = new SeasonPoster(Id.Create<SeasonPoster>(), part, PosterData, PosterType);

        dbContext.SeasonPosters.Add(poster);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return poster;
    }

    public async Task<SpecialEpisodePoster> CreateSpecialEpisodePoster(
        SpecialEpisode episode,
        CineasteDbContext dbContext)
    {
        var poster = new SpecialEpisodePoster(Id.Create<SpecialEpisodePoster>(), episode, PosterData, PosterType);

        dbContext.SpecialEpisodePosters.Add(poster);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return poster;
    }

    public async Task<LimitedSeriesPoster> CreateLimitedSeriesPoster(LimitedSeries movie, CineasteDbContext dbContext)
    {
        var poster = new LimitedSeriesPoster(Id.Create<LimitedSeriesPoster>(), movie, PosterData, PosterType);

        dbContext.LimitedSeriesPosters.Add(poster);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return poster;
    }

    public async Task<FranchisePoster> CreateFranchisePoster(Franchise franchise, CineasteDbContext dbContext)
    {
        var poster = new FranchisePoster(Id.Create<FranchisePoster>(), franchise, PosterData, PosterType);

        dbContext.FranchisePosters.Add(poster);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return poster;
    }

    public StreamableContent CreatePosterContent() =>
        new(() => new MemoryStream(PosterData), PosterData.Length, PosterType);

    public Validated<PosterUrlRequest> CreatePosterUrlRequest() =>
        new PosterUrlRequest("https://tolik.io").Validated();
}
