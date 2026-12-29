using Cineaste.Application.Franchises;
using Cineaste.Application.Lists;

namespace Cineaste.Endpoints;

public static class ListEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointConventionBuilder MapListEndpoints()
        {
            var list = endpoints.MapGroup("/list")
                .RequireAuthorization()
                .WithTags("List");

            list.MapGet("/", GetList)
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetList))
                .WithSummary("Get the list");

            list.MapGet("/items", GetListItems)
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetListItems))
                .WithSummary("Get list items");

            list.MapGet("/items/standalone", GetStandaloneListItems)
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetStandaloneListItems))
                .WithSummary("Get standalone list items");

            list.MapGet("/items/{id}", GetListItem)
                .ProducesProblem(() => new ListItemNotFoundException(Guid.CreateVersion7()))
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetListItem))
                .WithSummary("Get list item");

            list.MapGet(
                "/items/parent-franchise-{parentFranchiseId}/{sequenceNumber}", GetListItemByParentFranchise)
                .ProducesFranchiseNotFoundProblem()
                .ProducesProblem(() => new FranchiseItemWithNumberNotFoundException(Id.Create<Franchise>(), 1))
                .ProducesProblem(() => new FranchiseItemNotFoundException(
                    Guid.CreateVersion7(), FranchiseItemType.Movie))
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetListItemByParentFranchise))
                .WithSummary("Get list item by parent franchise and sequence number");

            list.MapGet("/settings", GetListSettings)
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetListSettings))
                .WithSummary("Get list settings");

            list.MapPut("/settings/configuration", UpdateListConfiguration)
                .ProducesListNotFoundProblem()
                .ProducesListConfigurationRequestValidationProblem()
                .WithName(nameof(UpdateListConfiguration))
                .WithSummary("Update list configuration");

            list.MapPut("/settings/kinds/movies", UpdateListMovieKinds)
                .ProducesListNotFoundProblem()
                .ProducesListKindsRequestValidationProblem()
                .WithName(nameof(UpdateListMovieKinds))
                .WithSummary("Update list movie kinds");

            list.MapPut("/settings/kinds/series", UpdateListSeriesKinds)
                .ProducesListNotFoundProblem()
                .ProducesListKindsRequestValidationProblem()
                .WithName(nameof(UpdateListSeriesKinds))
                .WithSummary("Update list series kinds");

            return list;
        }
    }

    public static async Task<Ok<ListModel>> GetList(
        ListService listService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listService.GetList(principal.ListId, token));

    public static async Task<Ok<OffsettableDataModel<ListItemModel>>> GetListItems(
        int offset,
        int size,
        ListService listService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listService.GetListItems(principal.ListId, offset, size, token));

    public static async Task<Ok<List<ListItemModel>>> GetStandaloneListItems(
        ListService listService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listService.GetStandaloneListItems(principal.ListId, token));

    public static async Task<Ok<ListItemModel>> GetListItem(
        Guid id,
        ListService listService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listService.GetListItem(principal.ListId, id, token));

    public static async Task<Ok<ListItemModel>> GetListItemByParentFranchise(
        Guid parentFranchiseId,
        int sequenceNumber,
        ListService listService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listService.GetListItemByParentFranchise(
            principal.ListId, Id.For<Franchise>(parentFranchiseId), sequenceNumber, token));

    public static async Task<Ok<ListSettingsModel>> GetListSettings(
        ListSettingsService listSettingsService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listSettingsService.GetListSettings(principal.ListId, token));

    public static async Task<Ok<ListConfigurationModel>> UpdateListConfiguration(
        ListConfigurationRequest request,
        ListSettingsService listSettingsService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await listSettingsService.UpdateListConfiguration(
            principal.ListId, request.Validated(), token));

    public static async Task<Ok<DataModel<ListKindWithUsageModel>>> UpdateListMovieKinds(
        ListKindsRequest request,
        ListSettingsService listSettingsService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(DataModel.Create(await listSettingsService.UpdateListMovieKinds(
            principal.ListId, request.Validated(), token)));

    public static async Task<Ok<DataModel<ListKindWithUsageModel>>> UpdateListSeriesKinds(
        ListKindsRequest request,
        ListSettingsService listSettingsService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(DataModel.Create(await listSettingsService.UpdateListSeriesKinds(
            principal.ListId, request.Validated(), token)));
}
