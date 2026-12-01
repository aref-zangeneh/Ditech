using Microsoft.Data.SqlClient;

namespace Persistence;

/// <summary>
/// Provides functionality to ensure the application's database exists
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Ensures that the database specified in the connection string exists. 
    /// If it does not exist, creates the database.
    /// </summary>
    public static void EnsureDatabaseExists()
    {
        var settings = DataSettingsManager.LoadSettings();

        if (string.IsNullOrEmpty(settings.ConnectionString) || settings.DataProvider != DataProviderType.SqlServer)
            return;

        var builder = new SqlConnectionStringBuilder(settings.ConnectionString)
        {
            InitialCatalog = "master" // ensure connection to system DB
        };

        using var connection = new SqlConnection(builder.ConnectionString);
        connection.Open();

        var checkDbCmd = $@"
            IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{settings.DatabaseName}')
            BEGIN
                CREATE DATABASE [{settings.DatabaseName}]
            END";

        using var command = new SqlCommand(checkDbCmd, connection);
        command.ExecuteNonQuery();
    }
}