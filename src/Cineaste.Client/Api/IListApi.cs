using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface IListApi
{
    [Get("/list")]
    Task<IApiResponse<ListModel>> GetList();

    [Get("/list/items")]
    Task<IApiResponse<OffsettableDataModel<ListItemModel>>> GetListItems(
        [Query] int offset, [Query] int size, CancellationToken token);

    [Get("/list/items/standalone")]
    Task<IApiResponse<ImmutableList<ListItemModel>>> GetStandaloneListItems();

    [Get("/list/items/{id}")]
    Task<IApiResponse<ListItemModel>> GetListItem(Guid id);

    [Get("/list/items/parent-franchise-{parentFranchiseId}/{sequenceNumber}")]
    Task<IApiResponse<ListItemModel>> GetListItemByParentFranchise(
        Guid parentFranchiseId, int sequenceNumber);

    [Put("/list/settings/configuration")]
    Task<IApiResponse<ListConfigurationModel>> UpdateListConfiguration([Body] ListConfigurationRequest request);

    [Put("/list/settings/kinds/movies")]
    Task<IApiResponse<DataModel<ListKindModel>>> UpdateListMovieKinds([Body] ListKindsRequest request);

    [Put("/list/settings/kinds/series")]
    Task<IApiResponse<DataModel<ListKindModel>>> UpdateListSeriesKinds([Body] ListKindsRequest request);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(DataModel<ListKindModel>))]
[JsonSerializable(typeof(IEnumerable<ListKindModel>))]
[JsonSerializable(typeof(IEnumerable<ListKindRequest>))]
[JsonSerializable(typeof(ImmutableList<ListKindModel>))]
[JsonSerializable(typeof(ImmutableList<ListKindRequest>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(ListConfigurationModel))]
[JsonSerializable(typeof(ListConfigurationRequest))]
[JsonSerializable(typeof(ListFranchiseItemModel))]
[JsonSerializable(typeof(ListItemModel))]
[JsonSerializable(typeof(ListItemType))]
[JsonSerializable(typeof(ListKindRequest))]
[JsonSerializable(typeof(ListKindsRequest))]
[JsonSerializable(typeof(ListKindModel))]
[JsonSerializable(typeof(ListKindTarget))]
[JsonSerializable(typeof(ListModel))]
[JsonSerializable(typeof(ListSortOrder))]
[JsonSerializable(typeof(OffsettableDataModel<ListItemModel>))]
[JsonSerializable(typeof(OffsetMetadata))]
public sealed partial class ListApiContext : JsonSerializerContext;
