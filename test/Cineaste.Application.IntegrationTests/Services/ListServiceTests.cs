using Cineaste.Application.Franchises;
using Cineaste.Application.Lists;
using Cineaste.Shared.Models.List;

using Microsoft.EntityFrameworkCore;

namespace Cineaste.Application.Services;

public class ListServiceTests(DbFixture dbFixture, ITestOutputHelper output)
{
    private readonly DbFixture dbFixture = dbFixture;
    private readonly ILogger<ListService> logger = XUnitLogger.Create<ListService>(output);

    [Fact(DisplayName = "GetList should return a correct list")]
    public async Task GetListShouldReturnCorrectList()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var list = await data.GetList(dbContext);

        // Act

        var model = await listService.GetList(data.ListId, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(list.Id.Value, model.Id);
        Assert.Equal(list.Configuration.Culture.ToString(), model.Config.Culture);
        Assert.Equal(list.Configuration.DefaultSeasonTitle, model.Config.DefaultSeasonTitle);
        Assert.Equal(list.Configuration.DefaultSeasonOriginalTitle, model.Config.DefaultSeasonOriginalTitle);

        Assert.Equal(list.MovieKinds.Count, model.MovieKinds.Count);

        foreach (var (kind, kindModel) in list.MovieKinds.OrderBy(kind => kind.SequenceNumber).Zip(model.MovieKinds))
        {
            Assert.Equal(kind.Id.Value, kindModel.Id);
            Assert.Equal(kind.Name, kindModel.Name);
            Assert.Equal(kind.WatchedColor.HexValue, kindModel.WatchedColor);
            Assert.Equal(kind.NotWatchedColor.HexValue, kindModel.NotWatchedColor);
            Assert.Equal(kind.NotReleasedColor.HexValue, kindModel.NotReleasedColor);
            Assert.Equal(ListKindTarget.Movie, kindModel.Target);
        }

        Assert.Equal(list.SeriesKinds.Count, model.SeriesKinds.Count);

        foreach (var (kind, kindModel) in list.SeriesKinds.OrderBy(kind => kind.SequenceNumber).Zip(model.SeriesKinds))
        {
            Assert.Equal(kind.Id.Value, kindModel.Id);
            Assert.Equal(kind.Name, kindModel.Name);
            Assert.Equal(kind.WatchedColor.HexValue, kindModel.WatchedColor);
            Assert.Equal(kind.NotWatchedColor.HexValue, kindModel.NotWatchedColor);
            Assert.Equal(kind.NotReleasedColor.HexValue, kindModel.NotReleasedColor);
            Assert.Equal(ListKindTarget.Series, kindModel.Target);
        }
    }

    [Fact(DisplayName = "GetList should throw if the list is not found")]
    public async Task GetListShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var listId = Id.Create<CineasteList>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listService.GetList(listId, TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    [Fact(DisplayName = "GetListItems should return correct items")]
    public async Task GetListItemsShouldReturnCorrectItems()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var list = await data.GetList(dbContext);

        await data.CreateMovie(dbContext);
        await data.CreateMovie(dbContext);
        await data.CreateRegularSeries(dbContext);
        await data.CreateRegularSeries(dbContext);

        int offset = 0;
        int size = list.Items.Count + 10;

        // Act

        var model = await listService.GetListItems(
            data.ListId, offset, size, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(list.Items.Count, model.Items.Count);
        Assert.Equal(offset, model.Metadata.Offset);
        Assert.Equal(size, model.Metadata.Size);
        Assert.Equal(list.Items.Count, model.Metadata.TotalItems);

        foreach (var (expectedItem, actualItem) in list.Items.Zip(model.Items))
        {
            Assert.Equal(expectedItem.ItemId, actualItem.Id);
            Assert.Equal(expectedItem.Title, actualItem.Title);
            Assert.Equal(expectedItem.OriginalTitle, actualItem.OriginalTitle);
            Assert.Equal(expectedItem.StartYear, actualItem.StartYear);
            Assert.Equal(expectedItem.EndYear, actualItem.EndYear);
            Assert.Equal(expectedItem.Color?.HexValue ?? String.Empty, actualItem.Color);
            Assert.Equal(expectedItem.SequenceNumber, actualItem.ListSequenceNumber);
            Assert.Equal(expectedItem.ParentFranchise?.Id.Value, actualItem.FranchiseItem?.FranchiseId);
            Assert.Equal(expectedItem.FranchiseSequenceNumber, actualItem.FranchiseItem?.SequenceNumber);
            Assert.Equal(expectedItem.FranchiseDisplayNumber, actualItem.FranchiseItem?.DisplayNumber);
            Assert.Equal(
                expectedItem.ParentFranchise?.IsLooselyConnected, actualItem.FranchiseItem?.IsLooselyConnected);
        }
    }

    [Fact(DisplayName = "GetListItems should throw if the list is not found")]
    public async Task GetListItemsShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var listId = Id.Create<CineasteList>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listService.GetListItems(listId, 0, 10, TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    [Fact(DisplayName = "GetListItem should return correct item")]
    public async Task GetListItemShouldReturnCorrectItem()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var movie = await data.CreateMovie(dbContext);
        await data.CreateMovie(dbContext);
        await data.CreateRegularSeries(dbContext);
        await data.CreateRegularSeries(dbContext);

        await dbContext.ListItems.ToListAsync(TestContext.Current.CancellationToken);
        await dbContext.FranchiseItems.ToListAsync(TestContext.Current.CancellationToken);
        await dbContext.Franchises.ToListAsync(TestContext.Current.CancellationToken);

        // Act

        var model = await listService.GetListItem(
            data.ListId, movie.Id.Value, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(movie.Id.Value, model.Id);
        Assert.Equal(ListItemType.Movie, model.Type);
        Assert.Equal(movie.Title.Name, model.Title);
        Assert.Equal(movie.OriginalTitle.Name, model.OriginalTitle);
        Assert.Equal(movie.Year, model.StartYear);
        Assert.Equal(movie.Year, model.EndYear);
        Assert.Equal(movie.ActiveColor.HexValue ?? String.Empty, model.Color);
        Assert.Equal(movie.ListItem!.SequenceNumber, model.ListSequenceNumber);

        if (movie.FranchiseItem is { } franchiseItem)
        {
            Assert.NotNull(model.FranchiseItem);
            Assert.Equal(franchiseItem.ParentFranchise.Id.Value, model.FranchiseItem.FranchiseId);
            Assert.Equal(franchiseItem.SequenceNumber, model.FranchiseItem.SequenceNumber);
            Assert.Equal(franchiseItem.DisplayNumber, model.FranchiseItem.DisplayNumber);
            Assert.Equal(franchiseItem.ParentFranchise.IsLooselyConnected, model.FranchiseItem.IsLooselyConnected);
        } else
        {
            Assert.Null(model.FranchiseItem);
        }
    }

    [Fact(DisplayName = "GetListItem should throw if the list is not found")]
    public async Task GetListItemShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var listId = Id.Create<CineasteList>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listService.GetListItem(listId, Guid.CreateVersion7(), TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    [Fact(DisplayName = "GetListItem should throw if the list item is not found")]
    public async Task GetListItemShouldThrowIfListItemNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var itemId = Guid.CreateVersion7();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListItemNotFoundException>(() =>
            listService.GetListItem(data.ListId, itemId, TestContext.Current.CancellationToken));

        Assert.Equal(itemId, exception.ItemId);
    }

    [Fact(DisplayName = "GetListItemByParentFranchise should return correct item")]
    public async Task GetListItemByParentFranchiseShouldReturnCorrectItem()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var movie = await data.CreateMovie(dbContext);
        await data.CreateMovie(dbContext);
        await data.CreateRegularSeries(dbContext);
        await data.CreateRegularSeries(dbContext);

        var franchise = await data.CreateFranchise(dbContext);
        franchise.AttachMovie(movie, true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        await dbContext.ListItems.ToListAsync(TestContext.Current.CancellationToken);
        await dbContext.FranchiseItems.ToListAsync(TestContext.Current.CancellationToken);
        await dbContext.Franchises.ToListAsync(TestContext.Current.CancellationToken);

        // Act

        var model = await listService.GetListItemByParentFranchise(
            data.ListId, franchise.Id, 1, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(movie.Id.Value, model.Id);
        Assert.Equal(ListItemType.Movie, model.Type);
        Assert.Equal(movie.Title.Name, model.Title);
        Assert.Equal(movie.OriginalTitle.Name, model.OriginalTitle);
        Assert.Equal(movie.Year, model.StartYear);
        Assert.Equal(movie.Year, model.EndYear);
        Assert.Equal(movie.ActiveColor.HexValue ?? String.Empty, model.Color);
        Assert.Equal(movie.ListItem!.SequenceNumber, model.ListSequenceNumber);

        if (movie.FranchiseItem is { } franchiseItem)
        {
            Assert.NotNull(model.FranchiseItem);
            Assert.Equal(franchiseItem.ParentFranchise.Id.Value, model.FranchiseItem.FranchiseId);
            Assert.Equal(franchiseItem.SequenceNumber, model.FranchiseItem.SequenceNumber);
            Assert.Equal(franchiseItem.DisplayNumber, model.FranchiseItem.DisplayNumber);
            Assert.Equal(franchiseItem.ParentFranchise.IsLooselyConnected, model.FranchiseItem.IsLooselyConnected);
        } else
        {
            Assert.Null(model.FranchiseItem);
        }
    }

    [Fact(DisplayName = "GetListItemByParentFranchise should throw if list is not found")]
    public async Task GetListItemByParentFranchiseShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var listId = Id.Create<CineasteList>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listService.GetListItemByParentFranchise(
                listId, Id.Create<Franchise>(), 1, TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    [Fact(DisplayName = "GetListItemByParentFranchise should throw if franchise is not found")]
    public async Task GetListItemByParentFranchiseShouldThrowIfFranchiseNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var franchiseId = Id.Create<Franchise>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<FranchiseNotFoundException>(() =>
            listService.GetListItemByParentFranchise(
                data.ListId, franchiseId, 1, TestContext.Current.CancellationToken));

        Assert.Equal(franchiseId, exception.FranchiseId);
    }

    [Fact(DisplayName = "GetListItemByParentFranchise should throw if item is not found")]
    public async Task GetListItemByParentFranchiseShouldThrowIfItemNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListService(dbContext);

        var movie = await data.CreateMovie(dbContext);
        await data.CreateMovie(dbContext);
        await data.CreateRegularSeries(dbContext);
        await data.CreateRegularSeries(dbContext);

        var franchise = await data.CreateFranchise(dbContext);
        franchise.AttachMovie(movie, true);

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        await dbContext.ListItems.ToListAsync(TestContext.Current.CancellationToken);
        await dbContext.FranchiseItems.ToListAsync(TestContext.Current.CancellationToken);
        await dbContext.Franchises.ToListAsync(TestContext.Current.CancellationToken);

        int sequenceNumber = franchise.Children.Count + 1;

        // Act + Assert

        var exception = await Assert.ThrowsAsync<FranchiseItemWithNumberNotFoundException>(() =>
            listService.GetListItemByParentFranchise(
                data.ListId, franchise.Id, sequenceNumber, TestContext.Current.CancellationToken));

        Assert.Equal(franchise.Id, exception.FranchiseId);
        Assert.Equal(sequenceNumber, exception.SequenceNumber);
    }

    private async ValueTask<DataFixture> CreateDataFixture()
    {
        var data = new DataFixture(this.dbFixture);
        await data.InitializeAsync();
        return data;
    }

    private ListService CreateListService(CineasteDbContext dbContext) =>
        new(dbContext, this.logger);
}

file static class Extensions
{
    extension(ListItem item)
    {
        public Guid ItemId =>
            item.Select(
                movie => movie.Id.Value,
                regularSeries => regularSeries.Id.Value,
                limitedSeries => limitedSeries.Id.Value,
                franchise => franchise.Id.Value);

        public string Title =>
            item.Select(
                movie => movie.Title.Name,
                regularSeries => regularSeries.Title.Name,
                limitedSeries => limitedSeries.Title.Name,
                franchise => franchise.ShowTitles && franchise.Title is not null
                    ? $"{franchise.Title.Name}:"
                    : String.Empty);

        public string OriginalTitle =>
            item.Select(
                movie => movie.OriginalTitle.Name,
                regularSeries => regularSeries.OriginalTitle.Name,
                limitedSeries => limitedSeries.OriginalTitle.Name,
                franchise => franchise.ShowTitles && franchise.OriginalTitle is not null
                    ? $"{franchise.OriginalTitle.Name}:"
                    : String.Empty);

        public Franchise? ParentFranchise =>
            item.Select(
                movie => movie.FranchiseItem?.ParentFranchise,
                regularSeries => regularSeries.FranchiseItem?.ParentFranchise,
                limitedSeries => limitedSeries.FranchiseItem?.ParentFranchise,
                franchise => franchise.FranchiseItem?.ParentFranchise);

        public int? FranchiseSequenceNumber =>
            item.Select(
                movie => movie.FranchiseItem?.SequenceNumber,
                regularSeries => regularSeries.FranchiseItem?.SequenceNumber,
                limitedSeries => limitedSeries.FranchiseItem?.SequenceNumber,
                franchise => franchise.FranchiseItem?.SequenceNumber);

        public int? FranchiseDisplayNumber =>
            item.Select(
                movie => movie.FranchiseItem?.DisplayNumber,
                series => series.FranchiseItem?.DisplayNumber,
                limitedSeries => limitedSeries.FranchiseItem?.DisplayNumber,
                franchise => franchise.FranchiseItem?.DisplayNumber);

        public Color? Color =>
            item.Select(
                movie => movie.ActiveColor,
                regularSeries => regularSeries.ActiveColor,
                limitedSeries => limitedSeries.ActiveColor,
                franchise => franchise.ActiveColor);
    }
}
