using Cineaste.Shared.Models.Franchise;

namespace Cineaste.Application.Franchises;

public sealed class FranchiseServiceTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<FranchiseService> logger = XUnitLogger.Create<FranchiseService>(output);

    [Fact(DisplayName = "GetFranchise should return the correct franchise")]
    public async Task GetFranchiseShouldReturnCorrectFranchise()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var franchise = await this.data.CreateFranchise(dbContext);

        franchise.AttachMovie(await this.data.CreateMovie(dbContext), true);
        franchise.AttachRegularSeries(await this.data.CreateRegularSeries(dbContext), true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualFranchise = await franchiseService.GetFranchise(
            this.data.ListId, franchise.Id, TestContext.Current.CancellationToken);

        // Assert

        AssertTitles(franchise, actualFranchise);

        Assert.Equal(franchise.Id, actualFranchise.Id);
        Assert.Equal(franchise.ShowTitles, actualFranchise.ShowTitles);
        Assert.Equal(franchise.IsLooselyConnected, actualFranchise.IsLooselyConnected);
        Assert.Equal(franchise.ContinueNumbering, actualFranchise.ContinueNumbering);
        Assert.Equal(franchise.TmdbId, actualFranchise.TmdbId);

        Assert.Equal(franchise.Children.Count, actualFranchise.Children.Count);

        foreach (var (item, actualItem) in franchise.Children.OrderBy(item => item.SequenceNumber)
            .Zip(actualFranchise.Children.OrderBy(item => item.SequenceNumber)))
        {
            Assert.Equal(item.SequenceNumber, actualItem.SequenceNumber);
            Assert.Equal(item.DisplayNumber, actualItem.DisplayNumber);

            Assert.Equal(item.Movie?.Id, actualItem.Movie?.Id);
            Assert.Equal(item.RegularSeries?.Id, actualItem.RegularSeries?.Id);
            Assert.Equal(item.LimitedSeries?.Id, actualItem.LimitedSeries?.Id);
            Assert.Equal(item.Franchise?.Id, actualItem.Franchise?.Id);

            AssertTitles(item.AllTitles, actualItem.AllTitles);

            Assert.Equal(item.StartYear, actualItem.StartYear);
            Assert.Equal(item.EndYear, actualItem.EndYear);
        }
    }

    [Fact(DisplayName = "GetFranchise should throw if franchise isn't found")]
    public async Task GetFranchiseShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var dummyId = Id.Create<Franchise>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<FranchiseNotFoundException>(() =>
            franchiseService.GetFranchise(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.FranchiseId);
    }

    [Fact(DisplayName = "AddFranchise should put it into the database")]
    public async Task AddFranchiseShouldPutItIntoDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);
        var request = this.CreateFranchiseRequest(movie.Id, movie.Kind.Id.Value, FranchiseKindSource.Movie);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualFranchise = await franchiseService.AddFranchise(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var franchise = await dbContext.Franchises.FindAsync(
            [actualFranchise.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(franchise);

        this.AssertFranchiseRequest(request, franchise);
    }

    [Fact(DisplayName = "AddFranchise should return a correct franchise")]
    public async Task AddFranchiseShouldReturnCorrectFranchise()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);
        var request = this.CreateFranchiseRequest(movie.Id, movie.Kind.Id.Value, FranchiseKindSource.Movie);

        dbContext.ChangeTracker.Clear();

        // Act

        var franchise = await franchiseService.AddFranchise(
            this.data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        this.AssertFranchiseRequest(request, franchise);
    }

    [Fact(DisplayName = "AddFranchise should throw if a franchise item is not found")]
    public async Task AddFranchiseShouldThrowIfItemNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);
        var dummyItemId = Guid.CreateVersion7();
        var request = this.CreateFranchiseRequest(movie.Id, movie.Kind.Id.Value, FranchiseKindSource.Movie) with
        {
            Items = ImmutableList.Create(new FranchiseItemRequest(dummyItemId, FranchiseItemType.Movie, 1, true))
                .AsValue()
        };

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<FranchiseItemsNotFoundException>(() =>
            franchiseService.AddFranchise(this.data.ListId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal([Id.For<Movie>(dummyItemId)], exception.MovieIds);
        Assert.Equal([], exception.RegularSeriesIds);
        Assert.Equal([], exception.FranchiseIds);
    }

    [Fact(DisplayName = "UpdateFranchise should update it in the database")]
    public async Task UpdateFranchiseShouldUpdateItInDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var movie1 = await this.data.CreateMovie(dbContext);
        var movie2 = await this.data.CreateMovie(dbContext);
        var movie3 = await this.data.CreateMovie(dbContext);

        var list = await this.data.GetList(dbContext);

        var franchise = await this.data.CreateFranchise(dbContext);
        franchise.AttachMovie(movie1, true);
        franchise.AttachMovie(movie2, true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = this.CreateFranchiseRequest(
            list.MovieKinds.First().Id.Value,
            FranchiseKindSource.Movie,
            showTitles: true,
            items:
            [
                new FranchiseItemRequest(movie1.Id.Value, FranchiseItemType.Movie, 1, true),
                new FranchiseItemRequest(movie3.Id.Value, FranchiseItemType.Movie, 2, true)
            ]);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualFranchise = await franchiseService.UpdateFranchise(
            this.data.ListId, franchise.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbFranchise = await dbContext.Franchises.FindAsync(
            [actualFranchise.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(dbFranchise);

        this.AssertFranchiseRequest(request, dbFranchise);
    }

    [Fact(DisplayName = "UpdateFranchise should return a correct franchise")]
    public async Task UpdateFranchiseShouldReturnCorrectFranchise()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var movie = await this.data.CreateMovie(dbContext);
        var franchise = await this.data.CreateFranchise(dbContext);
        franchise.AttachMovie(movie, true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = this.CreateFranchiseRequest(
            movie.Id, movie.Kind.Id.Value, FranchiseKindSource.Movie, showTitles: true);

        dbContext.ChangeTracker.Clear();

        // Act

        var actualFranchise = await franchiseService.UpdateFranchise(
            this.data.ListId, franchise.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        this.AssertFranchiseRequest(request, actualFranchise);
    }

    [Fact(DisplayName = "UpdateFranchise should throw if not found")]
    public async Task UpdateFranchiseShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var list = await this.data.GetList(dbContext);

        var movie = await this.data.CreateMovie(dbContext);
        var franchise = await this.data.CreateFranchise(dbContext);
        franchise.AttachMovie(movie, true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = this.CreateFranchiseRequest(
            movie.Id, list.MovieKinds.First().Id.Value, FranchiseKindSource.Movie, showTitles: true);

        var dummyId = Id.Create<Franchise>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<FranchiseNotFoundException>(() =>
            franchiseService.UpdateFranchise(
                this.data.ListId, dummyId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.FranchiseId);
    }

    [Fact(DisplayName = "RemoveFranchise should remote it from the database")]
    public async Task RemoveFranchiseShouldRemoveItFromDb()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var list = await this.data.GetList(dbContext);

        var movie = await this.data.CreateMovie(dbContext);
        var franchise = await this.data.CreateFranchise(dbContext);
        franchise.AttachMovie(movie, true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        dbContext.ChangeTracker.Clear();

        // Act

        await franchiseService.RemoveFranchise(this.data.ListId, franchise.Id, TestContext.Current.CancellationToken);

        // Assert

        Assert.True(dbContext.Franchises.All(f => f.Id != franchise.Id));
    }

    [Fact(DisplayName = "RemoveFranchise should throw if franchise isn't found")]
    public async Task RemoveFranchiseShouldThrowIfNotFound()
    {
        // Arrange

        var dbContext = this.data.CreateDbContext();
        var franchiseService = this.CreateFranchiseService(dbContext);

        var dummyId = Id.Create<Franchise>();

        dbContext.ChangeTracker.Clear();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<FranchiseNotFoundException>(() =>
            franchiseService.RemoveFranchise(this.data.ListId, dummyId, TestContext.Current.CancellationToken));

        Assert.Equal(dummyId, exception.FranchiseId);
    }

    private void AssertFranchiseRequest(FranchiseRequest request, Franchise franchise)
    {
        AssertTitles(request, franchise);

        var actualKindId = franchise.KindSource == FranchiseKindSource.Movie
            ? franchise.MovieKind.Id.Value
            : franchise.SeriesKind.Id.Value;

        Assert.Equal(request.KindId, actualKindId);
        Assert.Equal(request.KindSource, franchise.KindSource);
        Assert.Equal(request.ShowTitles, franchise.ShowTitles);
        Assert.Equal(request.IsLooselyConnected, franchise.IsLooselyConnected);
        Assert.Equal(request.ContinueNumbering, franchise.ContinueNumbering);
        Assert.Equal(request.TmdbId, franchise.TmdbId?.Value);

        foreach (var (itemRequest, item) in request.Items.OrderBy(item => item.SequenceNumber)
            .Zip(franchise.Children.OrderBy(item => item.SequenceNumber)))
        {
            Assert.Equal(itemRequest.SequenceNumber, item.SequenceNumber);
            Assert.Equal(itemRequest.ShouldDisplayNumber, item.DisplayNumber is not null);

            item.Do(
                movie => Assert.Equal(FranchiseItemType.Movie, itemRequest.Type),
                regularSeries => Assert.Equal(FranchiseItemType.RegularSeries, itemRequest.Type),
                limitedSeries => Assert.Equal(FranchiseItemType.LimitedSeries, itemRequest.Type),
                franchise => Assert.Equal(FranchiseItemType.Franchise, itemRequest.Type));
        }
    }

    private FranchiseService CreateFranchiseService(CineasteDbContext dbContext) =>
        new(dbContext, new ListProvider(dbContext), this.data.PosterProvider, this.logger);

    private FranchiseRequest CreateFranchiseRequest(
        Id<Movie> movieId,
        Guid kindId,
        FranchiseKindSource kindSource,
        bool showTitles = false) =>
        this.CreateFranchiseRequest(
            kindId,
            kindSource,
            showTitles,
            new FranchiseItemRequest(movieId.Value, FranchiseItemType.Movie, 1, true));

    private FranchiseRequest CreateFranchiseRequest(
        Guid kindId,
        FranchiseKindSource kindSource,
        bool showTitles = false,
        params FranchiseItemRequest[] items) =>
        new(
            ImmutableList.Create(new TitleRequest("Test", 1)).AsValue(),
            ImmutableList.Create(new TitleRequest("Test", 1)).AsValue(),
            ImmutableList.Create(items).AsValue(),
            kindId,
            kindSource,
            123,
            showTitles,
            false,
            false,
            null);
}
