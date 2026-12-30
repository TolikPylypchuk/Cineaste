using Npgsql;

namespace Cineaste.Application.External.Imdb;

internal sealed partial class DbImdbRatingUpdater(
    NpgsqlDataSource dataSource,
    IImdbRatingProvider ratingProvider,
    ILogger<DbImdbRatingUpdater> logger) : IImdbRatingImporter
{
    private readonly IImdbRatingProvider ratingProvider = ratingProvider;
    private readonly NpgsqlDataSource dataSource = dataSource;

    public async Task ImportImdbRatings(CancellationToken token = default)
    {
        this.LogStartedImportingRatings();

        var ratingsStream = await this.ratingProvider.GetRawImdbRatings(token);

        if (ratingsStream is not null)
        {
            await this.CopyRatingsIntoDb(ratingsStream, token);
        }

        this.LogFinishedImportingRatings();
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
                UPDATE regular_series
                SET imdb_rating = ratings.rating
                FROM saved_imdb_ratings ratings
                WHERE regular_series.imdb_id = ratings.id;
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

    [LoggerMessage(Level = LogLevel.Debug, Message = "Started importing IMDb ratings from the open dataset")]
    private partial void LogStartedImportingRatings();

    [LoggerMessage(Level = LogLevel.Debug, Message = "Finished importing IMDb ratings from the open dataset")]
    private partial void LogFinishedImportingRatings();

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updating IMDb ratings in the database")]
    private partial void LogUpdatingRatings();

    [LoggerMessage(Level = LogLevel.Debug, Message = "Updated IMDb ratings in the database")]
    private partial void LogUpdatedRatings();

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to update ratings from IMDb in the database")]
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
