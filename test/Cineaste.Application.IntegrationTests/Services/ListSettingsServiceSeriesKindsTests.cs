using Cineaste.Application.Kinds;
using Cineaste.Application.Lists;
using Cineaste.Shared.Models.List;

using Microsoft.EntityFrameworkCore;

namespace Cineaste.Application.Services;

public sealed class ListSettingsServiceSeriesKindsTests(DbFixture dbFixture, ITestOutputHelper output)
{
    private readonly DbFixture dbFixture = dbFixture;
    private readonly ILogger<ListSettingsService> logger = XUnitLogger.Create<ListSettingsService>(output);

    [Fact(DisplayName = "UpdateListSeriesKinds should update series kinds in the database")]
    public async Task UpdateListSeriesKindsShouldUpdateThemInDb()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var (kind1, kind2) = await this.SetSeriesKinds(data, dbContext, list);

        var request = new ListKindsRequest(
            [
                kind2.ToRequest(),
                kind1.ToRequest() with { Id = null }
            ]);

        // Act

        await listService.UpdateListSeriesKinds(
            data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbList = await dbContext.Lists.FindAsync([list.Id], TestContext.Current.CancellationToken);
        Assert.NotNull(dbList);

        Assert.Equal(request.Kinds.Count, dbList.SeriesKinds.Count);

        Assert.False(
            await dbContext.SeriesKinds.AnyAsync(k => k.Id == kind1.Id, TestContext.Current.CancellationToken));

        var dbKind1 = dbList.SeriesKinds.First();
        var dbKind2 = dbList.SeriesKinds.Last();

        Assert.Equal(kind2.Id, dbKind1.Id);
        Assert.Equal(kind2.Name, dbKind1.Name);
        Assert.Equal(kind2.WatchedColor, dbKind1.WatchedColor);
        Assert.Equal(kind2.NotWatchedColor, dbKind1.NotWatchedColor);
        Assert.Equal(kind2.NotReleasedColor, dbKind1.NotReleasedColor);
        Assert.Equal(1, dbKind1.SequenceNumber);

        Assert.NotEqual(kind1.Id, dbKind2.Id);
        Assert.Equal(kind1.Name, dbKind2.Name);
        Assert.Equal(kind1.WatchedColor, dbKind2.WatchedColor);
        Assert.Equal(kind1.NotWatchedColor, dbKind2.NotWatchedColor);
        Assert.Equal(kind1.NotReleasedColor, dbKind2.NotReleasedColor);
        Assert.Equal(2, dbKind2.SequenceNumber);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should return a correct configuration model")]
    public async Task UpdateListSeriesKindsShouldReturnCorrectModel()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var (kind1, kind2) = await this.SetSeriesKinds(data, dbContext, list);

        var request = new ListKindsRequest(
            [
                kind2.ToRequest(),
                kind1.ToRequest() with { Id = null }
            ]);

        // Act

        var models = await listService.UpdateListSeriesKinds(
            data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(request.Kinds.Count, models.Count);

        var model1 = models.First();
        var model2 = models.Last();

        Assert.Equal(kind2.Id.Value, model1.Id);
        Assert.Equal(kind2.Name, model1.Name);
        Assert.Equal(kind2.WatchedColor.HexValue, model1.WatchedColor);
        Assert.Equal(kind2.NotWatchedColor.HexValue, model1.NotWatchedColor);
        Assert.Equal(kind2.NotReleasedColor.HexValue, model1.NotReleasedColor);

        Assert.NotEqual(kind1.Id.Value, model2.Id);
        Assert.Equal(kind1.Name, model2.Name);
        Assert.Equal(kind1.WatchedColor.HexValue, model2.WatchedColor);
        Assert.Equal(kind1.NotWatchedColor.HexValue, model2.NotWatchedColor);
        Assert.Equal(kind1.NotReleasedColor.HexValue, model2.NotReleasedColor);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should replace the kind of a franchise")]
    public async Task UpdateListSeriesKindsShouldReplaceKindOfFranchise()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var franchise = await data.CreateFranchise(dbContext, await data.GetMovieKind(dbContext));

        var request = new ListKindsRequest([new ListKindRequest(null, "Kind", "#000000", "#000000", "#000000")]);

        // Act

        await listService.UpdateListSeriesKinds(
            list.Id, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbList = await dbContext.Lists.FindAsync([list.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(dbList);
        var dbSeriesKind = Assert.Single(dbList.SeriesKinds);

        Assert.Equal(dbSeriesKind.Id, franchise.SeriesKind.Id);
        Assert.NotEqual(data.SeriesKindId, franchise.SeriesKind.Id);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should throw if the list is not found")]
    public async Task UpdateListSeriesKindsShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var listId = Id.Create<CineasteList>();

        var request = new ListKindsRequest([new ListKindRequest(null, "Kind 1", "#FF0000", "#00FF00", "#0000FF")]);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listService.UpdateListSeriesKinds(listId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should throw if a kind doesn't belong to the list")]
    public async Task UpdateListSeriesKindsShouldThrowIfKindDoesNotBelongToList()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var (kind1, kind2) = await this.SetSeriesKinds(data, dbContext, list);

        var requestKindId = Guid.CreateVersion7();

        var request = new ListKindsRequest([kind1.ToRequest() with { Id = requestKindId }]);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeriesKindNotFoundException>(() =>
            listService.UpdateListSeriesKinds(list.Id, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(requestKindId, exception.KindId.Value);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should throw if a deleted kind is used in a series")]
    public async Task UpdateListSeriesKindsShouldThrowIfDeletedKindUsedInSeries()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var (kind1, kind2) = await this.SetSeriesKinds(data, dbContext, list);

        await data.CreateRegularSeries(dbContext, kind1);

        var request = new ListKindsRequest([kind2.ToRequest()]);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeriesKindsUsedException>(() =>
            listService.UpdateListSeriesKinds(list.Id, request.Validated(), TestContext.Current.CancellationToken));

        var kindId = Assert.Single(exception.KindIds);
        Assert.Equal(kind1.Id, kindId);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should throw if a deleted kind is used in a limited series")]
    public async Task UpdateListSeriesKindsShouldThrowIfDeletedKindUsedInLimitedSeries()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var (kind1, kind2) = await this.SetSeriesKinds(data, dbContext, list);

        await data.CreateLimitedSeries(dbContext, kind1);

        var request = new ListKindsRequest([kind2.ToRequest()]);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeriesKindsUsedException>(() =>
            listService.UpdateListSeriesKinds(list.Id, request.Validated(), TestContext.Current.CancellationToken));

        var kindId = Assert.Single(exception.KindIds);
        Assert.Equal(kind1.Id, kindId);
    }

    [Fact(DisplayName = "UpdateListSeriesKinds should throw if a deleted kind is used in a franchise")]
    public async Task UpdateListSeriesKindsShouldThrowIfDeletedKindUsedInFranchise()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var (kind1, kind2) = await this.SetSeriesKinds(data, dbContext, list);

        await data.CreateFranchise(dbContext, kind1);

        var request = new ListKindsRequest([kind2.ToRequest()]);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<SeriesKindsUsedException>(() =>
            listService.UpdateListSeriesKinds(list.Id, request.Validated(), TestContext.Current.CancellationToken));

        var kindId = Assert.Single(exception.KindIds);
        Assert.Equal(kind1.Id, kindId);
    }

    private async ValueTask<DataFixture> CreateDataFixture()
    {
        var data = new DataFixture(this.dbFixture);
        await data.InitializeAsync();
        return data;
    }

    private ListSettingsService CreateListSettingsService(CineasteDbContext dbContext) =>
        new(dbContext, this.logger);

    private async Task<(SeriesKind, SeriesKind)> SetSeriesKinds(
        DataFixture data,
        CineasteDbContext dbContext,
        CineasteList list)
    {
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        list.ClearSeriesKinds();

        var kind1 = data.CreateSeriesKind(list);
        var kind2 = data.CreateSeriesKind(list);

        kind1.Name = "Kind 1";
        kind1.Name = "Kind 2";

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return (kind1, kind2);
    }
}

file static class Extensions
{
    extension<TKind>(Kind<TKind> kind)
        where TKind : Kind<TKind>
    {
        public ListKindRequest ToRequest() =>
            new(
                kind.Id.Value,
                kind.Name,
                kind.WatchedColor.HexValue,
                kind.NotWatchedColor.HexValue,
                kind.NotReleasedColor.HexValue);
    }
}
