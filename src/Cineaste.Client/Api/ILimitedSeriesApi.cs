using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface ILimitedSeriesApi
{
    [Get("/limited-series/{id}")]
    public Task<IApiResponse<LimitedSeriesModel>> GetLimitedSeries(Guid id);

    [Post("/limited-series")]
    public Task<IApiResponse<LimitedSeriesModel>> AddLimitedSeries([Body] LimitedSeriesRequest request);

    [Put("/limited-series/{id}")]
    public Task<IApiResponse<LimitedSeriesModel>> UpdateLimitedSeries(Guid id, [Body] LimitedSeriesRequest request);

    [Delete("/limited-series/{id}")]
    public Task<IApiResponse> RemoveLimitedSeries(Guid id);

    [Post("/limited-series/{id}/convert-to-series")]
    public Task<IApiResponse<SeriesModel>> ConvertToSeries(Guid id);

    [Multipart]
    [Put("/limited-series/{id}/poster")]
    public Task<IApiResponse> SetLimitedSeriesPoster(Guid id, StreamPart file);

    [Put("/limited-series/{id}/poster")]
    public Task<IApiResponse> SetLimitedSeriesPoster(Guid id, [Body] PosterRequestBase request);

    [Delete("/limited-series/{id}/poster")]
    public Task<IApiResponse> RemoveLimitedSeriesPoster(Guid id);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(IEnumerable<TitleModel>))]
[JsonSerializable(typeof(IEnumerable<TitleRequest>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(LimitedSeriesModel))]
[JsonSerializable(typeof(LimitedSeriesRequest))]
[JsonSerializable(typeof(PosterRequestBase))]
[JsonSerializable(typeof(ReleasePeriodModel))]
[JsonSerializable(typeof(ReleasePeriodRequest))]
[JsonSerializable(typeof(SeriesReleaseStatus))]
[JsonSerializable(typeof(SeriesRequest))]
[JsonSerializable(typeof(SeriesWatchStatus))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class LimitedSeriesApiContext : JsonSerializerContext;
