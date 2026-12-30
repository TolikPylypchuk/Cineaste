using Hangfire;

namespace Cineaste.Jobs;

public static class Extensions
{
    extension(WebApplication app)
    {
        public void ConfigureScheduledJobs() =>
            app.Services.GetRequiredService<IRecurringJobManager>()
                .AddOrUpdate<ImportImdbRatingsJob>(
                    "import-imdb-ratings",
                    job => job.RunAsync(CancellationToken.None),
                    Cron.Weekly(DayOfWeek.Tuesday),
                    new()
                    {
                        TimeZone = TimeZoneInfo.Utc,
                        MisfireHandling = MisfireHandlingMode.Ignorable
                    });
    }
}
