using System.IO.Compression;

using Microsoft.Extensions.Options;

namespace Cineaste.Application.External.Imdb;

internal sealed partial class DatasetImdbRatingProvider(
    HttpClient httpClient,
    IOptions<ImdbOptions> imdbOptions,
    ILogger<DatasetImdbRatingProvider> logger) : IImdbRatingProvider
{
    private readonly HttpClient httpClient = httpClient;
    private readonly ImdbOptions imdbOptions = imdbOptions.Value;

    public async Task<Stream?> GetRawImdbRatings(CancellationToken token = default)
    {
        try
        {
            this.LogFetchingRatings();

            var buffer = new MemoryStream();

            await using (var response = await this.httpClient.GetStreamAsync(
                this.imdbOptions.RatingsDataEndpoint, token))
            {
                await using var zipStream = new GZipStream(response, CompressionMode.Decompress);
                await zipStream.CopyToAsync(buffer, token);
            }

            this.LogFetchedRatings();

            buffer.Position = 0;
            return buffer;
        } catch (Exception e)
        {
            this.LogFailedToFetchRatings(e);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Fetching IMDb ratings from the open dataset")]
    private partial void LogFetchingRatings();

    [LoggerMessage(Level = LogLevel.Debug, Message = "Fetched IMDb ratings from the open dataset")]
    private partial void LogFetchedRatings();

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to fetch ratings from IMDb")]
    private partial void LogFailedToFetchRatings(Exception e);
}
