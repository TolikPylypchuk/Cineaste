using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface IMovieApi
{
    [Get("/movies/{id}")]
    public Task<IApiResponse<MovieModel>> GetMovie(Guid id);

    [Post("/movies")]
    public Task<IApiResponse<MovieModel>> AddMovie([Body] MovieRequest request);

    [Put("/movies/{id}")]
    public Task<IApiResponse<MovieModel>> UpdateMovie(Guid id, [Body] MovieRequest request);

    [Delete("/movies/{id}")]
    public Task<IApiResponse> RemoveMovie(Guid id);

    [Multipart]
    [Put("/movies/{id}/poster")]
    public Task<IApiResponse> SetMoviePoster(Guid id, StreamPart file);

    [Put("/movies/{id}/poster")]
    public Task<IApiResponse> SetMoviePoster(Guid id, [Body] PosterRequestBase request);

    [Delete("/movies/{id}/poster")]
    public Task<IApiResponse> RemoveMoviePoster(Guid id);
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(IEnumerable<TitleModel>))]
[JsonSerializable(typeof(IEnumerable<TitleRequest>))]
[JsonSerializable(typeof(ImmutableList<TitleModel>))]
[JsonSerializable(typeof(ImmutableValueList<TitleRequest>))]
[JsonSerializable(typeof(MovieModel))]
[JsonSerializable(typeof(MovieRequest))]
[JsonSerializable(typeof(PosterRequestBase))]
[JsonSerializable(typeof(TitleModel))]
[JsonSerializable(typeof(TitleRequest))]
public sealed partial class MovieApiContext : JsonSerializerContext;
