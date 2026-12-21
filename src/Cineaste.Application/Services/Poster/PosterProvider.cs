using System.Net.Http.Headers;

namespace Cineaste.Application.Services.Poster;

internal sealed partial class PosterProvider(HttpClient httpClient, ILogger<PosterProvider> logger) : IPosterProvider
{
    private readonly HttpClient httpClient = httpClient;

    public Task<StreamableContent> FetchPoster(
        Validated<PosterUrlRequest> request,
        CancellationToken token = default) =>
        this.FetchPoster(request.Value.Url, token);

    private async Task<StreamableContent> FetchPoster(string url, CancellationToken token = default)
    {
        try
        {
            this.LogFetchingPosterFromUrl(url);

            var response = await this.httpClient.GetAsync(url, token);

            if (!response.IsSuccessStatusCode)
            {
                this.LogUnsuccessfulPosterFetchResponse(url);
                throw await this.ExceptionFromResponse(url, response, token);
            }

            return await this.GetContent(response, url, token);
        } catch (Exception e) when (e is PosterException or OperationCanceledException)
        {
            throw;
        } catch (Exception e)
        {
            this.LogPosterFetchException(e, url);
            throw new PosterFetchException(e);
        }
    }

    private async Task<StreamableContent> GetContent(HttpResponseMessage response, string url, CancellationToken token)
    {
        string contentType = response.Content.Headers.ContentType?.MediaType
            ?? throw new NoPosterContentTypeException(url);

        long contentLength = response.Content.Headers.ContentLength
            ?? throw new NoPosterContentLengthException(url);

        if (!PosterContentTypes.AcceptedImageContentTypes.Contains(contentType))
        {
            throw new UnsupportedPosterTypeException(contentType, url);
        }

        var responseBody = await response.Content.ReadAsStreamAsync(token);

        this.LogFetchedPosterFromUrl(url);
        return new StreamableContent(() => responseBody, contentLength, contentType);
    }

    private async Task<PosterFetchResponseException> ExceptionFromResponse(
        string url,
        HttpResponseMessage response,
        CancellationToken token = default)
    {
        var responseData = new OriginalResponseDetails(
            (int)response.StatusCode,
            response.Headers.ToDictionary(),
            await response.Content.ReadAsStringAsync(token));

        throw new PosterFetchResponseException(url, responseData);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Fetching a poster from a remote URL: {Url}")]
    private partial void LogFetchingPosterFromUrl(string url);

    [LoggerMessage(Level = LogLevel.Information, Message = "Fetched a poster from a remote URL: {Url}")]
    private partial void LogFetchedPosterFromUrl(string url);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Unsuccessful response when fetching a poster from a remote URL: {Url}")]
    private partial void LogUnsuccessfulPosterFetchResponse(string url);

    [LoggerMessage(Level = LogLevel.Error, Message = "Exception when fetching a poster from a remote URL: {Url}")]
    private partial void LogPosterFetchException(Exception e, string url);
}

file static class Extensions
{
    extension(HttpResponseHeaders headers)
    {
        public ImmutableDictionary<string, object> ToDictionary() =>
            headers.ToImmutableDictionary(header => header.Key, header => header.Value.ToStringOrList());
    }

    extension(IEnumerable<string> value)
    {
        private object ToStringOrList()
        {
            var list = value.ToList();
            return list.Count == 1 ? list[0] : list;
        }
    }
}
