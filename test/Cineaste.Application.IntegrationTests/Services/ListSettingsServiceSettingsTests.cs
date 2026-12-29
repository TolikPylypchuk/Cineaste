using Cineaste.Application.Lists;
using Cineaste.Shared.Models.List;

namespace Cineaste.Application.Services;

public sealed class ListSettingsServiceSettingsTests(DbFixture dbFixture, ITestOutputHelper output)
{
    private readonly DbFixture dbFixture = dbFixture;
    private readonly ILogger<ListSettingsService> logger = XUnitLogger.Create<ListSettingsService>(output);

    [Fact(DisplayName = "GetListSettings should return a correct list settings")]
    public async Task GetListSettingsShouldReturnCorrectListSettings()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listSettingsService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        foreach (var kind in list.MovieKinds)
        {
            await data.CreateMovie(dbContext, kind);
        }

        foreach (var kind in list.SeriesKinds)
        {
            await data.CreateRegularSeries(dbContext, kind);
        }

        var unusedMovieKind = data.CreateMovieKind(list);
        unusedMovieKind.Name = "Unused movie kind";

        var unusedSeriesKind = data.CreateSeriesKind(list);
        unusedSeriesKind.Name = "Unused series kind";

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act

        var model = await listSettingsService.GetListSettings(data.ListId, TestContext.Current.CancellationToken);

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
            Assert.Equal(unusedMovieKind.Id.Value == kindModel.Id, !kindModel.Used);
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
            Assert.Equal(unusedSeriesKind.Id.Value == kindModel.Id, !kindModel.Used);
        }
    }

    [Fact(DisplayName = "GetListSettings should throw if the list is not found")]
    public async Task GetListSettingsShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listSettingsService = this.CreateListSettingsService(dbContext);

        var listId = Id.Create<CineasteList>();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listSettingsService.GetListSettings(listId, TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    private ListSettingsService CreateListSettingsService(CineasteDbContext dbContext) =>
        new(dbContext, this.logger);

    private async ValueTask<DataFixture> CreateDataFixture()
    {
        var data = new DataFixture(this.dbFixture);
        await data.InitializeAsync();
        return data;
    }
}
