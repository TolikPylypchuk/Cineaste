using Cineaste.Application.Identity;
using Cineaste.Core.Domain.External.Imdb;
using Cineaste.Core.Domain.External.RottenTomatoes;
using Cineaste.Core.Domain.External.Tmdb;

namespace Cineaste.Data;

internal sealed partial class TestDataProvider(
    CineasteDbContext dbContext,
    IUserRegistrationService userRegistrationService,
    ILogger<TestDataProvider> logger)
{
    private readonly CineasteDbContext dbContext = dbContext;
    private readonly IUserRegistrationService userRegistrationService = userRegistrationService;
    private readonly ILogger<TestDataProvider> logger = logger;

    public async Task CreateTestDataIfNeeded()
    {
        bool listsPresentInDb = await this.dbContext.Lists.AnyAsync();

        if (listsPresentInDb)
        {
            return;
        }

        var strategy = this.dbContext.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await this.dbContext.Database.BeginTransactionAsync();

            try
            {
                var invitationCode = new CineasteUserInvitationCode(Id.Create<CineasteUserInvitationCode>());
                this.dbContext.UserInvitationCodes.Add(invitationCode);

                await this.dbContext.SaveChangesAsync();

                var (user, result) = await this.userRegistrationService.RegisterUser(
                    "test@email.com", "123Password!", invitationCode.Id.Value);

                if (!result.Succeeded)
                {
                    if (this.logger.IsEnabled(LogLevel.Error))
                    {
                        foreach (var error in result.Errors)
                        {
                            this.LogUserRegistrationError(error.Code, error.Description);
                        }
                    }

                    return;
                }

                if (await this.dbContext.Lists.FindAsync(user.ListId) is { } list)
                {
                    await this.FillList(list);
                } else
                {
                    this.LogCouldNotGetUserList();
                }

                await this.dbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            } catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }

    private async Task FillList(CineasteList list)
    {
        var liveActionMovie = list.MovieKinds.First(kind => kind.Name == "Live-Action");
        var animatedMovie = list.MovieKinds.First(kind => kind.Name == "Animation");
        var liveActionSeries = list.SeriesKinds.First(kind => kind.Name == "Live-Action");
        var animatedSeries = list.SeriesKinds.First(kind => kind.Name == "Animation");

        list.AddMovie(await this.CreateMovie(
            "12 Angry Men", liveActionMovie, 1957, "tt0050083", 389, "m/1000013-12_angry_men"));

        list.AddMovie(await this.CreateMovie(
            "Anatomy of a Fall",
            "Anatomie d'une chute",
            liveActionMovie,
            2023,
            "tt17009710",
            915935,
            "m/anatomy_of_a_fall"));

        list.AddMovie(
            await this.CreateMovie("Poor Things", liveActionMovie, 2023, "tt14230458", 792307, "m/poor_things"));

        list.AddMovie(await this.CreateMovie("The Departed", liveActionMovie, 2006, "tt0407887", 1422, "m/departed"));

        list.AddMovie(await this.CreateMovie("Up", animatedMovie, 2009, "tt1049413", 14160, "m/up"));

        list.AddMovie(await this.CreateMovie(
            "Everything Everywhere All at Once",
            liveActionMovie,
            2022,
            "tt6710474",
            545611,
            "m/everything_everywhere_all_at_once"));

        list.AddMovie(await this.CreateMovie(
            "The Grand Budapest Hotel", liveActionMovie, 2014, "tt2278388", 120467, "m/the_grand_budapest_hotel"));

        list.AddMovie(await this.CreateMovie("Soul", animatedMovie, 2020, "tt2948372", 508442, "m/soul_2020"));

        list.AddMovie(await this.CreateMovie("Tangled", animatedMovie, 2010, "tt0398286", 38757, "m/tangled"));

        list.AddMovie(await this.CreateMovie(
            "Pulp Fiction", liveActionMovie, 1994, "tt0110912", 680, "m/pulp_fiction"));

        list.AddMovie(await this.CreateMovie(
            "The Intouchables", "Intouchables", liveActionMovie, 2011, "tt1675434", 77338, "m/the_intouchables"));

        list.AddMovie(await this.CreateMovie(
            "Amélie", "Le fabuleux destin d'Amélie Poulain", liveActionMovie, 2001, "tt0211915", 194, "m/amelie"));

        list.AddMovie(await this.CreateMovie("Ratatouille", animatedMovie, 2007, "tt0382932", 2062, "m/ratatouille"));

        list.AddMovie(await this.CreateMovie(
            "Scott Pilgrim vs. the World", liveActionMovie, 2010, "tt0446029", 22538, "m/scott_pilgrims_vs_the_world"));

        list.AddLimitedSeries(await this.BandOfBrothers(liveActionSeries));
        list.AddRegularSeries(await this.MrRobot(liveActionSeries));
        list.AddRegularSeries(await this.Sherlock(liveActionSeries));

        var lotr = this.CreateFranchise(
            "The Lord of the Rings",
            liveActionMovie,
            liveActionSeries,
            FranchiseKindSource.Movie,
            119,
            showTitles: false);

        var lotr1 = await this.CreateMovie(
            "The Lord of the Rings: The Fellowship of the Ring",
            liveActionMovie,
            2001,
            "tt0120737",
            120,
            "m/the_lord_of_the_rings_the_fellowship_of_the_ring");

        var lotr2 = await this.CreateMovie(
            "The Lord of the Rings: The Two Towers",
            liveActionMovie,
            2002,
            "tt0167261",
            121,
            "m/the_lord_of_the_rings_the_two_towers");

        var lotr3 = await this.CreateMovie(
            "The Lord of the Rings: The Return of the King",
            liveActionMovie,
            2003,
            "tt0167260",
            122,
            "m/the_lord_of_the_rings_the_return_of_the_king");

        lotr.AttachMovie(lotr1, true);
        lotr.AttachMovie(lotr2, true);
        lotr.AttachMovie(lotr3, true);

        list.AddFranchise(lotr);
        list.AddMovie(lotr1);
        list.AddMovie(lotr2);
        list.AddMovie(lotr3);

        var dollars = this.CreateFranchise(
            "Dollars Trilogy", liveActionMovie, liveActionSeries, FranchiseKindSource.Movie, isLooselyConnected: true);

        var dollars1 = await this.CreateMovie(
            "A Fistful of Dollars",
            "Per un pugno di dollari",
            liveActionMovie,
            1964,
            "tt0058461",
            391,
            "m/fistful_of_dollars");

        var dollars2 = await this.CreateMovie(
            "For a Few Dollars More",
            "Per qualche dollaro in più",
            liveActionMovie,
            1965,
            "tt0059578",
            938,
            "m/for_a_few_dollars_more");

        var dollars3 = await this.CreateMovie(
            "The Good, the Bad and the Ugly",
            "Il buono, il brutto, il cattivo",
            liveActionMovie,
            1966,
            "tt0060196",
            429,
            "m/the_good_the_bad_and_the_ugly");

        dollars.AttachMovie(dollars1, true);
        dollars.AttachMovie(dollars2, true);
        dollars.AttachMovie(dollars3, true);

        list.AddFranchise(dollars);
        list.AddMovie(dollars1);
        list.AddMovie(dollars2);
        list.AddMovie(dollars3);

        var dune = this.CreateFranchise(
            "Dune", liveActionMovie, liveActionSeries, FranchiseKindSource.Movie, 726871, showTitles: false);

        var dune1 = await this.CreateMovie("Dune", liveActionMovie, 2021, "tt1160419", 438631, "m/dune_2020");

        var dune2 = await this.CreateMovie(
            "Dune: Part Two", liveActionMovie, 1965, "tt15239678", 693134, "m/dune_part_two");

        var duneProphecy = await this.DuneProphecy(liveActionSeries);

        var dune3 = await this.CreateMovie(
            "Dune: Part Three", liveActionMovie, 2026, "tt31378509", 1170608, "m/dune_part_three");

        dune.AttachMovie(dune1, true);
        dune.AttachMovie(dune2, true);
        dune.AttachRegularSeries(duneProphecy, false);
        dune.AttachMovie(dune3, true);

        list.AddFranchise(dune);
        list.AddMovie(dune1);
        list.AddMovie(dune2);
        list.AddRegularSeries(duneProphecy);
        list.AddMovie(dune3);

        var dc = this.CreateFranchise("DC Universe", liveActionMovie, liveActionSeries, FranchiseKindSource.Movie);
        var godsAndMonsters = this.CreateFranchise(
            "Chapter One: Gods and Monsters", liveActionMovie, liveActionSeries, FranchiseKindSource.Movie);

        dc.AttachFranchise(godsAndMonsters, true);

        var creatureCommandos = await this.CreatureCommandos(animatedSeries);

        var superman = await this.CreateMovie(
            "Superman", liveActionMovie, 2025, "tt5950044", 1061474, "m/superman_2025");

        var supergirl = await this.CreateMovie(
            "Supergirl", liveActionMovie, 2026, "tt8814476", 1081003, "m/supergirl_2026");

        var lanterns = await this.Lanterns(liveActionSeries);

        var clayface = await this.CreateMovie("Clayface", liveActionMovie, 2026, "tt34890576", 1400940, "m/clayface");

        var manOfTomorrow = await this.CreateMovie(
            "Man of Tomorrow", liveActionMovie, 2027, "tt37833661", 1523140, "m/man_of_tomorrow", isReleased: false);

        godsAndMonsters.AttachRegularSeries(creatureCommandos, true);
        godsAndMonsters.AttachMovie(superman, true);
        godsAndMonsters.AttachMovie(supergirl, true);
        godsAndMonsters.AttachRegularSeries(lanterns, true);
        godsAndMonsters.AttachMovie(clayface, true);
        godsAndMonsters.AttachMovie(manOfTomorrow, true);

        list.AddFranchise(dc);
        list.AddFranchise(godsAndMonsters);
        list.AddRegularSeries(creatureCommandos);
        list.AddMovie(superman);
        list.AddMovie(supergirl);
        list.AddRegularSeries(lanterns);
        list.AddMovie(clayface);
        list.AddMovie(manOfTomorrow);

        list.SortItems();
    }

    private Task<Movie> CreateMovie(
        string title,
        MovieKind kind,
        int year,
        string imdbId,
        int tmdbId,
        string rottenTomatoesId,
        bool isReleased = true) =>
        this.CreateMovie(title, title, kind, year, imdbId, tmdbId, rottenTomatoesId, isReleased);

    private async Task<Movie> CreateMovie(
        string title,
        string originalTitle,
        MovieKind kind,
        int year,
        string imdbIdString,
        int tmdbId,
        string rottenTomatoesId,
        bool isReleased = true)
    {
        var imdbId = new ImdbId(imdbIdString);

        return new(
            Id.Create<Movie>(),
            [new(title, 1, false), new(originalTitle, 1, true)],
            year,
            isWatched: isReleased,
            isReleased: isReleased,
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(tmdbId),
            RottenTomatoesId = new RottenTomatoesId(rottenTomatoesId),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private async Task<LimitedSeries> BandOfBrothers(SeriesKind kind)
    {
        const string title = "Band of Brothers";
        var imdbId = new ImdbId("tt0185906");

        return new(
            Id.Create<LimitedSeries>(),
            [new(title, 1, false), new(title, 1, true)],
            new(Month.September, 2001, Month.November, 2001, false, 10),
            SeriesWatchStatus.Watched,
            SeriesReleaseStatus.Finished,
            "HBO",
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(4613),
            RottenTomatoesId = new RottenTomatoesId("tv/band_of_brothers"),
            RottenTomatoesSubId = new RottenTomatoesId("tv/band_of_brothers/s01"),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private async Task<RegularSeries> DuneProphecy(SeriesKind kind)
    {
        const string title = "Dune: Prophecy";
        const string network = "HBO";

        var part1 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.November, 2024, Month.December, 2024, false, 6))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/dune_prophecy/s01")
        };

        var season1 = new Season(
            Id.Create<Season>(),
            [new("Season 1", 1, false), new("Season 1", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 1,
            [part1]);

        var part2 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.February, 2027, Month.April, 2027, false, 6))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/dune_prophecy/s02")
        };

        var season2 = new Season(
            Id.Create<Season>(),
            [new("Season 2", 1, false), new("Season 2", 1, true)],
            SeasonWatchStatus.NotWatched,
            SeasonReleaseStatus.NotStarted,
            network,
            sequenceNumber: 2,
            [part2]);

        var imdbId = new ImdbId("tt10466872");

        return new(
            Id.Create<RegularSeries>(),
            [new(title, 1, false), new(title, 1, true)],
            [season1, season2],
            [],
            SeriesWatchStatus.Watching,
            SeriesReleaseStatus.Running,
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(90228),
            RottenTomatoesId = new RottenTomatoesId("tv/dune_prophecy"),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private async Task<RegularSeries> MrRobot(SeriesKind kind)
    {
        const string title = "Mr. Robot";
        const string network = "USA";

        var part1 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.June, 2015, Month.September, 2015, false, 10))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/mr_robot/s01")
        };

        var season1 = new Season(
            Id.Create<Season>(),
            [new("Season 1", 1, false), new("Season 1", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 1,
            [part1]);

        var part2 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.July, 2016, Month.September, 2016, false, 12))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/mr_robot/s02")
        };

        var season2 = new Season(
            Id.Create<Season>(),
            [new("Season 2", 1, false), new("Season 2", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 2,
            [part2]);

        var part3 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.October, 2017, Month.December, 2017, false, 10))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/mr_robot/s03")
        };

        var season3 = new Season(
            Id.Create<Season>(),
            [new("Season 3", 1, false), new("Season 3", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 3,
            [part3]);

        var part4 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.October, 2019, Month.December, 2019, false, 13))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/mr_robot/s04")
        };

        var season4 = new Season(
            Id.Create<Season>(),
            [new("Season 4", 1, false), new("Season 4", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 4,
            [part4]);

        var imdbId = new ImdbId("tt4158110");

        return new(
            Id.Create<RegularSeries>(),
            [new(title, 1, false), new(title, 1, true)],
            [season1, season2, season3, season4],
            [],
            SeriesWatchStatus.Watched,
            SeriesReleaseStatus.Finished,
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(62560),
            RottenTomatoesId = new RottenTomatoesId("tv/mr_robot"),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private async Task<RegularSeries> Sherlock(SeriesKind kind)
    {
        const string title = "Sherlock";
        const string network = "BBC One";

        var part1 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.July, 2010, Month.August, 2010, false, 3))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/sherlock/s01")
        };

        var season1 = new Season(
            Id.Create<Season>(),
            [new("Season 1", 1, false), new("Season 1", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 1,
            [part1]);

        var part2 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.January, 2012, Month.January, 2012, false, 3))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/sherlock/s02")
        };

        var season2 = new Season(
            Id.Create<Season>(),
            [new("Season 2", 1, false), new("Season 2", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 2,
            [part2]);

        var part3 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.January, 2014, Month.January, 2014, false, 3))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/sherlock/s03")
        };

        var season3 = new Season(
            Id.Create<Season>(),
            [new("Season 3", 1, false), new("Season 3", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 3,
            [part3]);

        var episode = new SpecialEpisode(
            Id.Create<SpecialEpisode>(),
            [new("The Abominable Bride", 1, false), new("The Abominable Bride", 1, true)],
            month: Month.January,
            year: 2016,
            isWatched: true,
            isReleased: true,
            network,
            sequenceNumber: 4)
        {
            RottenTomatoesId = new RottenTomatoesId("tv/sherlock/15886"),
            TmdbSpecialEpisode = new(0, 9)
        };

        var part4 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.January, 2017, Month.January, 2017, false, 3))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/sherlock/s04")
        };

        var season4 = new Season(
            Id.Create<Season>(),
            [new("Season 4", 1, false), new("Season 4", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 5,
            [part4]);

        var imdbId = new ImdbId("tt1475582");

        return new(
            Id.Create<RegularSeries>(),
            [new(title, 1, false), new(title, 1, true)],
            [season1, season2, season3, season4],
            [episode],
            SeriesWatchStatus.Watched,
            SeriesReleaseStatus.Finished,
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(19885),
            RottenTomatoesId = new RottenTomatoesId("tv/sherlock"),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private async Task<RegularSeries> CreatureCommandos(SeriesKind kind)
    {
        const string title = "Creature Commandos";
        const string network = "HBO";

        var part1 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.December, 2024, Month.January, 2025, false, 7))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/creature_commandos/s01")
        };

        var season1 = new Season(
            Id.Create<Season>(),
            [new("Season 1", 1, false), new("Season 1", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 1,
            [part1]);

        var part2 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.September, 2027, Month.October, 2027, false, 7))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/creature_commandos/s02")
        };

        var season2 = new Season(
            Id.Create<Season>(),
            [new("Season 2", 1, false), new("Season 2", 1, true)],
            SeasonWatchStatus.NotWatched,
            SeasonReleaseStatus.NotStarted,
            network,
            sequenceNumber: 2,
            [part2]);

        var imdbId = new ImdbId("tt26545355");

        return new(
            Id.Create<RegularSeries>(),
            [new(title, 1, false), new(title, 1, true)],
            [season1, season2],
            [],
            SeriesWatchStatus.Watching,
            SeriesReleaseStatus.Running,
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(219543),
            RottenTomatoesId = new RottenTomatoesId("tv/creature_commandos"),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private async Task<RegularSeries> Lanterns(SeriesKind kind)
    {
        const string title = "Lanterns";
        const string network = "HBO";

        var part1 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.August, 2026, Month.October, 2026, false, 8))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/lanterns/s01")
        };

        var season1 = new Season(
            Id.Create<Season>(),
            [new("Season 1", 1, false), new("Season 1", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 1,
            [part1]);

        var part2 = new SeasonPart(Id.Create<SeasonPart>(), new(Month.August, 2028, Month.October, 2028, false, 8))
        {
            RottenTomatoesId = new RottenTomatoesId("tv/lanterns/s02")
        };

        var season2 = new Season(
            Id.Create<Season>(),
            [new("Season 2", 1, false), new("Season 2", 1, true)],
            SeasonWatchStatus.Watched,
            SeasonReleaseStatus.Finished,
            network,
            sequenceNumber: 2,
            [part2]);

        var imdbId = new ImdbId("tt26545992");

        return new(
            Id.Create<RegularSeries>(),
            [new(title, 1, false), new(title, 1, true)],
            [season1, season2],
            [],
            SeriesWatchStatus.Watching,
            SeriesReleaseStatus.Running,
            kind)
        {
            ImdbId = imdbId,
            TmdbId = new TmdbId(95350),
            RottenTomatoesId = new RottenTomatoesId("tv/lanterns"),
            ImdbRating = await this.GetImdbRating(imdbId)
        };
    }

    private Franchise CreateFranchise(
        string title,
        MovieKind movieKind,
        SeriesKind seriesKind,
        FranchiseKindSource kindSource,
        int? tmdbId = null,
        bool? showTitles = null,
        bool isLooselyConnected = false) =>
        new(
            Id.Create<Franchise>(),
            title is not null ? [new(title, 1, false), new(title, 1, true)] : new List<Title>(),
            movieKind,
            seriesKind,
            kindSource,
            showTitles: showTitles ?? title is not null,
            isLooselyConnected: isLooselyConnected,
            continueNumbering: false)
        {
            TmdbId = TmdbId.Nullable(tmdbId)
        };

    private async Task<ImdbRating?> GetImdbRating(ImdbId imdbId) =>
        (await this.dbContext.SavedImdbRatings.FindAsync(imdbId))?.Rating;

    [LoggerMessage(Level = LogLevel.Error, Message = "Error when registering a test user: {Description} ({Code})")]
    private partial void LogUserRegistrationError(string code, string description);

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not get the test user's list")]
    private partial void LogCouldNotGetUserList();
}
