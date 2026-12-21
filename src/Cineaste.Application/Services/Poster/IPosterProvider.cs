namespace Cineaste.Application.Services.Poster;

public interface IPosterProvider
{
    Task<StreamableContent> FetchPoster(Validated<PosterUrlRequest> request, CancellationToken token = default);
}
