using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface IFranchiseApi
{
    [Get("/franchises/{id}")]
    public Task<IApiResponse<FranchiseModel>> GetFranchise(Guid id);

    [Post("/franchises")]
    public Task<IApiResponse<FranchiseModel>> AddFranchise([Body] FranchiseRequest request);

    [Put("/franchises/{id}")]
    public Task<IApiResponse<FranchiseModel>> UpdateFranchise(Guid id, [Body] FranchiseRequest request);

    [Delete("/franchises/{id}")]
    public Task<IApiResponse> RemoveFranchise(Guid id);

    [Multipart]
    [Put("/franchises/{id}/poster")]
    public Task<IApiResponse> SetFranchisePoster(Guid id, StreamPart file);

    [Put("/franchises/{id}/poster")]
    public Task<IApiResponse> SetFranchisePoster(Guid id, [Body] PosterUrlRequest request);

    [Delete("/franchises/{id}/poster")]
    public Task<IApiResponse> RemoveFranchisePoster(Guid id);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(IEnumerable<FranchiseItemModel>))]
[JsonSerializable(typeof(IEnumerable<FranchiseItemRequest>))]
[JsonSerializable(typeof(IEnumerable<TitleModel>))]
[JsonSerializable(typeof(IEnumerable<TitleRequest>))]
[JsonSerializable(typeof(FranchiseItemInfoModel))]
[JsonSerializable(typeof(FranchiseItemModel))]
[JsonSerializable(typeof(FranchiseItemRequest))]
[JsonSerializable(typeof(FranchiseItemType))]
[JsonSerializable(typeof(FranchiseKindSource))]
[JsonSerializable(typeof(FranchiseModel))]
[JsonSerializable(typeof(FranchiseRequest))]
[JsonSerializable(typeof(ImmutableList<FranchiseItemModel>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableList<FranchiseItemRequest>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(PosterUrlRequest))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class FranchiseApiContext : JsonSerializerContext;
