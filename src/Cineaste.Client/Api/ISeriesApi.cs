using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface ISeriesApi
{
    [Get("/series/{id}")]
    public Task<IApiResponse<SeriesModel>> GetSeries(Guid id);

    [Post("/series")]
    public Task<IApiResponse<SeriesModel>> AddSeries([Body] SeriesRequest request);

    [Put("/series/{id}")]
    public Task<IApiResponse<SeriesModel>> UpdateSeries(Guid id, [Body] SeriesRequest request);

    [Delete("/series/{id}")]
    public Task<IApiResponse> RemoveSeries(Guid id);

    [Post("/series/{id}/convert-to-limited-series")]
    public Task<IApiResponse<LimitedSeriesModel>> ConvertToLimitedSeries(Guid id);

    [Multipart]
    [Put("/series/{id}/poster")]
    public Task<IApiResponse> SetSeriesPoster(Guid id, StreamPart file);

    [Put("/series/{id}/poster")]
    public Task<IApiResponse> SetSeriesPoster(Guid id, [Body] PosterRequestBase request);

    [Delete("/series/{id}/poster")]
    public Task<IApiResponse> RemoveSeriesPoster(Guid id);

    [Multipart]
    [Put("/series/{seriesId}/seasons/periods/{periodId}/poster")]
    public Task<IApiResponse> SetSeasonPoster(Guid seriesId, Guid periodId, StreamPart file);

    [Put("/series/{seriesId}/seasons/periods/{periodId}/poster")]
    public Task<IApiResponse> SetSeasonPoster(Guid seriesId, Guid periodId, [Body] PosterRequestBase request);

    [Delete("/series/{seriesId}/seasons/periods/{periodId}/poster")]
    public Task<IApiResponse> RemoveSeasonPoster(Guid seriesId, Guid periodId);

    [Multipart]
    [Put("/series/{seriesId}/special-episodes/{episodeId}/poster")]
    public Task<IApiResponse> SetSpecialEpisodePoster(Guid seriesId, Guid episodeId, StreamPart file);

    [Put("/series/{seriesId}/special-episodes/{episodeId}/poster")]
    public Task<IApiResponse> SetSpecialEpisodePoster(Guid seriesId, Guid episodeId, [Body] PosterRequestBase request);

    [Delete("/series/{seriesId}/special-episodes/{episodeId}/poster")]
    public Task<IApiResponse> RemoveSpecialEpisodePoster(Guid seriesId, Guid episodeId);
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
[JsonSerializable(typeof(PosterRequestBase))]
[JsonSerializable(typeof(ReleasePeriodModel))]
[JsonSerializable(typeof(ReleasePeriodRequest))]
[JsonSerializable(typeof(SeasonModel))]
[JsonSerializable(typeof(SeasonPartModel))]
[JsonSerializable(typeof(SeasonPartRequest))]
[JsonSerializable(typeof(SeasonReleaseStatus))]
[JsonSerializable(typeof(SeasonRequest))]
[JsonSerializable(typeof(SeasonWatchStatus))]
[JsonSerializable(typeof(SeriesModel))]
[JsonSerializable(typeof(SeriesReleaseStatus))]
[JsonSerializable(typeof(SeriesRequest))]
[JsonSerializable(typeof(SeriesWatchStatus))]
[JsonSerializable(typeof(SimpleCultureModel))]
[JsonSerializable(typeof(SpecialEpisodeModel))]
[JsonSerializable(typeof(SpecialEpisodeRequest))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class SeriesApiContext : JsonSerializerContext;
