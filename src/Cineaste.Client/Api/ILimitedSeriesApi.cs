using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface ILimitedSeriesApi
{
    [Get("/limited-series/{id}")]
    Task<IApiResponse<LimitedSeriesModel>> GetLimitedSeries(Guid id);

    [Post("/limited-series")]
    Task<IApiResponse<LimitedSeriesModel>> AddLimitedSeries([Body] LimitedSeriesRequest request);

    [Put("/limited-series/{id}")]
    Task<IApiResponse<LimitedSeriesModel>> UpdateLimitedSeries(Guid id, [Body] LimitedSeriesRequest request);

    [Delete("/limited-series/{id}")]
    Task<IApiResponse> RemoveLimitedSeries(Guid id);

    [Post("/limited-series/{id}/convert-to-regular-series")]
    Task<IApiResponse<RegularSeriesModel>> ConvertToRegularSeries(Guid id);

    [Post("/limited-series/{id}/tmdb/update-rating")]
    Task<IApiResponse<LimitedSeriesModel>> UpdateLimitedSeriesTmdbRating(Guid id);

    [Multipart]
    [Put("/limited-series/{id}/poster/file")]
    Task<IApiResponse> SetLimitedSeriesPoster(Guid id, StreamPart file);

    [Put("/limited-series/{id}/poster/url")]
    Task<IApiResponse> SetLimitedSeriesPoster(Guid id, [Body] PosterUrlRequest request);

    [Delete("/limited-series/{id}/poster")]
    Task<IApiResponse> RemoveLimitedSeriesPoster(Guid id);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(IEnumerable<TitleModel>))]
[JsonSerializable(typeof(IEnumerable<TitleRequest>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(LimitedSeriesModel))]
[JsonSerializable(typeof(LimitedSeriesRequest))]
[JsonSerializable(typeof(PosterUrlRequest))]
[JsonSerializable(typeof(ReleasePeriodModel))]
[JsonSerializable(typeof(ReleasePeriodRequest))]
[JsonSerializable(typeof(SeriesReleaseStatus))]
[JsonSerializable(typeof(RegularSeriesModel))]
[JsonSerializable(typeof(SeriesWatchStatus))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class LimitedSeriesApiContext : JsonSerializerContext;
