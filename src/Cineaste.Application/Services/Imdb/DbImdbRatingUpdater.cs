using Npgsql;

namespace Cineaste.Application.Services.Imdb;

internal sealed partial class DbImdbRatingUpdater(
    NpgsqlDataSource dataSource,
    IImdbRatingProvider ratingProvider,
    ILogger<DbImdbRatingUpdater> logger) : IImdbRatingUpdater
{
    private readonly IImdbRatingProvider ratingProvider = ratingProvider;
    private readonly NpgsqlDataSource dataSource = dataSource;

    public async Task UpdateImdbRatings(CancellationToken token = default)
    {
        this.LogStartedUpdatingRatings();

        var ratingsStream = await this.ratingProvider.GetRawImdbRatings(token);

        if (ratingsStream is not null)
        {
            await this.CopyRatingsIntoDb(ratingsStream, token);
        }

        this.LogFinishedUpdatingRatings();
    }

    private async Task CopyRatingsIntoDb(Stream ratingsStream, CancellationToken token)
    {
        try
        {
            this.LogUpdatingRatings();

            await using var connection = await this.dataSource.OpenConnectionAsync(token);
            await using var tx = await connection.BeginTransactionAsync(token);

            var executor = new SqlExecutor(connection, tx, token);

            await executor.ExecuteSql("TRUNCATE saved_imdb_ratings");

            await using (var copy = await connection.BeginTextImportAsync(
                """
                COPY saved_imdb_ratings (id, rating, vote_count) FROM STDIN
                (FORMAT csv, DELIMITER E'\t', QUOTE E'\x01', HEADER TRUE)
                """,
                token))
            {
                await ratingsStream.CopyToAsync(copy.BaseStream, token);
            }

            await executor.ExecuteSql(
                """
                UPDATE movies
                SET imdb_rating = ratings.rating
                FROM saved_imdb_ratings ratings
                WHERE movies.imdb_id = ratings.id;
                """);

            await executor.ExecuteSql(
                """
                UPDATE series
                SET imdb_rating = ratings.rating
                FROM saved_imdb_ratings ratings
                WHERE series.imdb_id = ratings.id;
                """);

            await executor.ExecuteSql(
                """
                UPDATE limited_series
                SET imdb_rating = ratings.rating
                FROM saved_imdb_ratings ratings
                WHERE limited_series.imdb_id = ratings.id;
                """);

            await tx.CommitAsync(token);

            this.LogUpdatedRatings();
        } catch (Exception e)
        {
            this.LogFailedToUpdateRatings(e);
        }
    }

    [LoggerMessage("Started updating IMDb ratings from the open dataset", Level = LogLevel.Debug)]
    private partial void LogStartedUpdatingRatings();

    [LoggerMessage("Finished updating IMDb ratings from the open dataset", Level = LogLevel.Debug)]
    private partial void LogFinishedUpdatingRatings();

    [LoggerMessage("Updating IMDb ratings in the database", Level = LogLevel.Debug)]
    private partial void LogUpdatingRatings();

    [LoggerMessage("Updated IMDb ratings in the database", Level = LogLevel.Debug)]
    private partial void LogUpdatedRatings();

    [LoggerMessage("Failed to update ratings from IMDb in the database", Level = LogLevel.Error)]
    private partial void LogFailedToUpdateRatings(Exception e);
}

file struct SqlExecutor(NpgsqlConnection connection, NpgsqlTransaction tx, CancellationToken token)
{
    public readonly async Task ExecuteSql(string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection, tx);
        await command.ExecuteNonQueryAsync(token);
    }
}
