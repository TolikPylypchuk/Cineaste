using Cineaste.Application.External.Imdb;

using Hangfire;

namespace Cineaste.Jobs;

public sealed partial class ImportImdbRatingsJob(
    IImdbRatingImporter imdbRatingUpdater,
    ILogger<ImportImdbRatingsJob> logger)
{
    private readonly IImdbRatingImporter imdbRatingUpdater = imdbRatingUpdater;

    [AutomaticRetry(Attempts = 3)]
    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    public async Task RunAsync(CancellationToken token)
    {
        this.LogExecutingJob();
        await this.imdbRatingUpdater.ImportImdbRatings(token);
        this.LogExecutedJob();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Executing the scheduled job to import IMDb ratings")]
    private partial void LogExecutingJob();

    [LoggerMessage(Level = LogLevel.Information, Message = "Executed the scheduled job to import IMDb ratings")]
    private partial void LogExecutedJob();
}
