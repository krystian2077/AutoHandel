using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace AutoHandel.Infrastructure.Tests.Persistence;

/// <summary>
/// Recreates the test database once per test run from the same scripts as production (db/001, 002, 101),
/// so the tests check the real schema, constraints and defaults, not an in-memory imitation.
/// The connection string comes from the user environment variable AUTOHANDEL_TEST_DB.
/// </summary>
public sealed partial class TestDatabase : IAsyncLifetime
{
    private static readonly string[] _scripts = ["001_schema.sql", "002_reference_data.sql", "101_widen_exchange_rates.sql"];

    public TestDatabase()
    {
        ConnectionString = Environment.GetEnvironmentVariable("AUTOHANDEL_TEST_DB")
            ?? throw new InvalidOperationException(
                "Set the user environment variable AUTOHANDEL_TEST_DB (database AutoHandel_Test on localhost).");
        DatabaseName = new SqlConnectionStringBuilder(ConnectionString).InitialCatalog;

        // Safety net: this class drops the database, so it refuses anything that is not a test database.
        if (!DatabaseName.EndsWith("_Test", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Refusing to recreate '{DatabaseName}': the name must end with _Test.");
        }
    }

    public string ConnectionString { get; }

    private string DatabaseName { get; }

    public async Task InitializeAsync()
    {
        var master = new SqlConnectionStringBuilder(ConnectionString) { InitialCatalog = "master" }.ConnectionString;
        await using var connection = new SqlConnection(master);
        await connection.OpenAsync();

        await ExecuteAsync(connection, DropDatabaseSql());
        foreach (var script in _scripts)
        {
            foreach (var batch in SplitBatches(ReadScriptForTestDatabase(script)))
            {
                await ExecuteAsync(connection, batch);
            }
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private string DropDatabaseSql() => $"""
        IF DB_ID(N'{DatabaseName}') IS NOT NULL
        BEGIN
            ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            DROP DATABASE [{DatabaseName}];
        END
        """;

    // The scripts target the database "AutoHandel"; point them at the test database instead.
    private string ReadScriptForTestDatabase(string fileName)
    {
        var sql = File.ReadAllText(Path.Combine(FindDbFolder(), fileName));
        return sql
            .Replace("DB_ID(N'AutoHandel')", $"DB_ID(N'{DatabaseName}')", StringComparison.Ordinal)
            .Replace("CREATE DATABASE AutoHandel;", $"CREATE DATABASE [{DatabaseName}];", StringComparison.Ordinal)
            .Replace("USE AutoHandel;", $"USE [{DatabaseName}];", StringComparison.Ordinal);
    }

    // "GO" is a sqlcmd separator, not T-SQL, so the client has to split the script into batches itself.
    private static IEnumerable<string> SplitBatches(string sql) =>
        GoSeparator().Split(sql).Where(batch => !string.IsNullOrWhiteSpace(batch));

    private static async Task ExecuteAsync(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string FindDbFolder()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "AutoHandel.sln")))
        {
            folder = folder.Parent;
        }

        return folder is null
            ? throw new DirectoryNotFoundException("AutoHandel.sln not found above the test output folder.")
            : Path.Combine(folder.FullName, "db");
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex GoSeparator();
}

/// <summary>All database tests share one TestDatabase and run one after another (xUnit collection).</summary>
[CollectionDefinition(Name)]
public sealed class DatabaseGroup : ICollectionFixture<TestDatabase>
{
    public const string Name = "Database";
}
