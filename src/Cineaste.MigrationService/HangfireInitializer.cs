using Hangfire.PostgreSql;

using Npgsql;

namespace Cineaste.MigrationService;

internal sealed class HangfireInitializer(NpgsqlDataSource dataSource)
{
    public void InitializeHangfire()
    {
        using var connection = dataSource.OpenConnection();
        PostgreSqlObjectsInstaller.Install(connection);
    }
}
