namespace Cineaste.Application.Posters;

public interface IPosterProvider
{
    Task<StreamableContent> FetchPoster(Validated<PosterUrlRequest> request, CancellationToken token = default);
}
