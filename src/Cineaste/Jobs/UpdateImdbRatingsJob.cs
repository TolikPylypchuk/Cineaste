using Cineaste.Application.External.Imdb;

using Hangfire;

namespace Cineaste.Jobs;

public sealed partial class UpdateImdbRatingsJob(
    IImdbRatingUpdater imdbRatingUpdater,
    ILogger<UpdateImdbRatingsJob> logger)
{
    private readonly IImdbRatingUpdater imdbRatingUpdater = imdbRatingUpdater;

    [AutomaticRetry(Attempts = 3)]
    [DisableConcurrentExecution(timeoutInSeconds: 60)]
    public async Task RunAsync(CancellationToken token)
    {
        this.LogExecutingJob();
        await this.imdbRatingUpdater.UpdateImdbRatings(token);
        this.LogExecutedJob();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Executing the scheduled job to update IMDb ratings")]
    private partial void LogExecutingJob();

    [LoggerMessage(Level = LogLevel.Information, Message = "Executed the scheduled job to update IMDb ratings")]
    private partial void LogExecutedJob();
}
