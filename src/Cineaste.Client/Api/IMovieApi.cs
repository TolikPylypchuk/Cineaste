using System.Text.Json.Serialization;

namespace Cineaste.Client.Api;

public interface IMovieApi
{
    [Get("/movies/{id}")]
    Task<IApiResponse<MovieModel>> GetMovie(Guid id);

    [Post("/movies")]
    Task<IApiResponse<MovieModel>> AddMovie([Body] MovieRequest request);

    [Put("/movies/{id}")]
    Task<IApiResponse<MovieModel>> UpdateMovie(Guid id, [Body] MovieRequest request);

    [Delete("/movies/{id}")]
    Task<IApiResponse> RemoveMovie(Guid id);

    [Put("/movies/{id}/tmdb-id")]
    Task<IApiResponse<MovieModel>> UpdateMovieTmdbId(Guid id);

    [Multipart]
    [Put("/movies/{id}/poster/file")]
    Task<IApiResponse> SetMoviePoster(Guid id, StreamPart file);

    [Put("/movies/{id}/poster/url")]
    Task<IApiResponse> SetMoviePoster(Guid id, [Body] PosterUrlRequest request);

    [Delete("/movies/{id}/poster")]
    Task<IApiResponse> RemoveMoviePoster(Guid id);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(IEnumerable<TitleModel>))]
[JsonSerializable(typeof(IEnumerable<TitleRequest>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(MovieModel))]
[JsonSerializable(typeof(MovieRequest))]
[JsonSerializable(typeof(PosterUrlRequest))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class MovieApiContext : JsonSerializerContext;
