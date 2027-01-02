using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface IRegularSeriesApi
{
    [Get("/regular-series/{id}")]
    Task<IApiResponse<RegularSeriesModel>> GetRegularSeries(Guid id);

    [Post("/series")]
    Task<IApiResponse<RegularSeriesModel>> AddRegularSeries([Body] RegularSeriesRequest request);

    [Put("/regular-series/{id}")]
    Task<IApiResponse<RegularSeriesModel>> UpdateRegularSeries(Guid id, [Body] RegularSeriesRequest request);

    [Delete("/regular-series/{id}")]
    Task<IApiResponse> RemoveRegularSeries(Guid id);

    [Post("/regular-series/{id}/convert-to-limited-series")]
    Task<IApiResponse<LimitedSeriesModel>> ConvertToLimitedSeries(Guid id);

    [Post("/regular-series/{id}/tmdb/update-rating")]
    Task<IApiResponse<RegularSeriesModel>> UpdateRegularSeriesTmdbRating(Guid id);

    [Multipart]
    [Put("/regular-series/{id}/poster/file")]
    Task<IApiResponse> SetRegularSeriesPoster(Guid id, StreamPart file);

    [Put("/regular-series/{id}/poster/url")]
    Task<IApiResponse> SetRegularSeriesPoster(Guid id, [Body] PosterUrlRequest request);

    [Delete("/regular-series/{id}/poster")]
    Task<IApiResponse> RemoveRegularSeriesPoster(Guid id);

    [Multipart]
    [Put("/regular-series/{regularSeriesId}/seasons/parts/{periodId}/poster/file")]
    Task<IApiResponse> SetSeasonPoster(Guid regularSeriesId, Guid periodId, StreamPart file);

    [Put("/regular-series/{regularSeriesId}/seasons/parts/{periodId}/poster/url")]
    Task<IApiResponse> SetSeasonPoster(Guid regularSeriesId, Guid periodId, [Body] PosterUrlRequest request);

    [Delete("/regular-series/{regularSeriesId}/seasons/parts/{periodId}/poster")]
    Task<IApiResponse> RemoveSeasonPoster(Guid regularSeriesId, Guid periodId);

    [Multipart]
    [Put("/regular-series/{regularSeriesId}/special-episodes/{episodeId}/poster/file")]
    Task<IApiResponse> SetSpecialEpisodePoster(Guid regularSeriesId, Guid episodeId, StreamPart file);

    [Put("/regular-series/{regularSeriesId}/special-episodes/{episodeId}/poster/url")]
    Task<IApiResponse> SetSpecialEpisodePoster(Guid regularSeriesId, Guid episodeId, [Body] PosterUrlRequest request);

    [Delete("/regular-series/{regularSeriesId}/special-episodes/{episodeId}/poster")]
    Task<IApiResponse> RemoveSpecialEpisodePoster(Guid regularSeriesId, Guid episodeId);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(IEnumerable<ReleasePeriodModel>))]
[JsonSerializable(typeof(IEnumerable<ReleasePeriodRequest>))]
[JsonSerializable(typeof(IEnumerable<SeasonModel>))]
[JsonSerializable(typeof(IEnumerable<SeasonRequest>))]
[JsonSerializable(typeof(IEnumerable<SeasonPartModel>))]
[JsonSerializable(typeof(IEnumerable<SeasonPartRequest>))]
[JsonSerializable(typeof(IEnumerable<SpecialEpisodeModel>))]
[JsonSerializable(typeof(IEnumerable<SpecialEpisodeRequest>))]
[JsonSerializable(typeof(IEnumerable<TitleModel>))]
[JsonSerializable(typeof(IEnumerable<TitleRequest>))]
[JsonSerializable(typeof(ImmutableList<ReleasePeriodModel>))]
[JsonSerializable(typeof(ImmutableList<SeasonPartModel>))]
[JsonSerializable(typeof(ImmutableList<SeasonRequest>))]
[JsonSerializable(typeof(ImmutableList<SpecialEpisodeRequest>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableValueList<ReleasePeriodRequest>))]
[JsonSerializable(typeof(ImmutableValueList<SeasonPartRequest>))]
[JsonSerializable(typeof(ImmutableValueList<SeasonRequest>))]
[JsonSerializable(typeof(ImmutableValueList<SpecialEpisodeRequest>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(LimitedSeriesModel))]
[JsonSerializable(typeof(PosterUrlRequest))]
[JsonSerializable(typeof(ReleasePeriodModel))]
[JsonSerializable(typeof(ReleasePeriodRequest))]
[JsonSerializable(typeof(SeasonModel))]
[JsonSerializable(typeof(SeasonPartModel))]
[JsonSerializable(typeof(SeasonPartRequest))]
[JsonSerializable(typeof(SeasonReleaseStatus))]
[JsonSerializable(typeof(SeasonRequest))]
[JsonSerializable(typeof(SeasonWatchStatus))]
[JsonSerializable(typeof(RegularSeriesModel))]
[JsonSerializable(typeof(SeriesReleaseStatus))]
[JsonSerializable(typeof(RegularSeriesRequest))]
[JsonSerializable(typeof(SeriesWatchStatus))]
[JsonSerializable(typeof(SimpleCultureModel))]
[JsonSerializable(typeof(SpecialEpisodeModel))]
[JsonSerializable(typeof(SpecialEpisodeRequest))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class SeriesApiContext : JsonSerializerContext;
