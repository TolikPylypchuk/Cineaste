using System.ComponentModel;

using Cineaste.Application.Lists;
using Cineaste.Shared.Models.List;

namespace Cineaste.Application.Services;

public sealed class ListSettingsServiceConfigurationTests(DbFixture dbFixture, ITestOutputHelper output)
{
    private readonly DbFixture dbFixture = dbFixture;
    private readonly ILogger<ListSettingsService> logger = XUnitLogger.Create<ListSettingsService>(output);

    [Fact(DisplayName = "UpdateListConfiguration should update the configuration in the database")]
    public async Task UpdateListConfigurationShouldUpdateItInDb()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var request = this.CreateListConfigurationRequest();

        // Act

        await listService.UpdateListConfiguration(
            data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        var dbList = await dbContext.Lists.FindAsync([list.Id], TestContext.Current.CancellationToken);
        Assert.NotNull(dbList);

        var dbConfiguration = dbList.Configuration;

        Assert.Equal(request.Culture, dbConfiguration.Culture.ToString());
        Assert.Equal(request.DefaultSeasonTitle, dbConfiguration.DefaultSeasonTitle);
        Assert.Equal(request.DefaultSeasonOriginalTitle, dbConfiguration.DefaultSeasonOriginalTitle);
        Assert.Equal(request.FirstSortOrder, dbConfiguration.SortingConfiguration.FirstSortOrder);
        Assert.Equal(request.SecondSortOrder, dbConfiguration.SortingConfiguration.SecondSortOrder);
        Assert.Equal(request.SortDirection, dbConfiguration.SortingConfiguration.SortDirection);
    }

    [Fact(DisplayName = "UpdateListConfiguration should return a correct configuration model")]
    public async Task UpdateListConfigurationShouldReturnCorrectModel()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var list = await data.GetList(dbContext);

        var request = this.CreateListConfigurationRequest();

        // Act

        var model = await listService.UpdateListConfiguration(
            data.ListId, request.Validated(), TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(request.Culture, model.Culture);
        Assert.Equal(request.DefaultSeasonTitle, model.DefaultSeasonTitle);
        Assert.Equal(request.DefaultSeasonOriginalTitle, model.DefaultSeasonOriginalTitle);
        Assert.Equal(request.FirstSortOrder, model.FirstSortOrder);
        Assert.Equal(request.SecondSortOrder, model.SecondSortOrder);
        Assert.Equal(request.SortDirection, model.SortDirection);
    }

    [Fact(DisplayName = "UpdateListConfiguration should throw if the list is not found")]
    public async Task UpdateListConfigurationShouldThrowIfListNotFound()
    {
        // Arrange

        await using var data = await this.CreateDataFixture();
        await using var dbContext = data.CreateDbContext();
        var listService = this.CreateListSettingsService(dbContext);

        var listId = Id.Create<CineasteList>();
        var request = this.CreateListConfigurationRequest();

        // Act + Assert

        var exception = await Assert.ThrowsAsync<ListNotFoundException>(() =>
            listService.UpdateListConfiguration(listId, request.Validated(), TestContext.Current.CancellationToken));

        Assert.Equal(listId, exception.ListId);
    }

    private async ValueTask<DataFixture> CreateDataFixture()
    {
        var data = new DataFixture(this.dbFixture);
        await data.InitializeAsync();
        return data;
    }

    private ListSettingsService CreateListSettingsService(CineasteDbContext dbContext) =>
        new(dbContext, this.logger);

    private ListConfigurationRequest CreateListConfigurationRequest() =>
        new(
            "en-US",
            "Season #",
            "Original season #",
            ListSortOrder.ByTitle,
            ListSortOrder.ByYear,
            ListSortDirection.Ascending);
}
