using Microsoft.Data.SqlClient;

namespace SikkhaMontri.Api.Tests.Infrastructure;

/// <summary>
/// A throwaway SQL Server database per test run (Testcontainers is not available on this machine; CI uses a SQL Server
/// service container). Server comes from SM_TEST_SQL, default localhost with Windows auth.
/// </summary>
public static class TestDatabase
{
    public static string Server => Environment.GetEnvironmentVariable("SM_TEST_SQL")
        ?? "Server=localhost;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

    public static string NewConnectionString(string prefix)
    {
        var b = new SqlConnectionStringBuilder(Server) { InitialCatalog = $"{prefix}_Test_{Guid.NewGuid():N}"[..40] };
        return b.ConnectionString;
    }

    /// <summary>Drops only databases this test run created (names start with the test prefix).</summary>
    public static void Drop(string connectionString)
    {
        var b = new SqlConnectionStringBuilder(connectionString);
        var name = b.InitialCatalog;
        if (!name.Contains("_Test_", StringComparison.Ordinal)) throw new InvalidOperationException("Refusing to drop a non-test database.");
        b.InitialCatalog = "master";
        SqlConnection.ClearAllPools();
        using var conn = new SqlConnection(b.ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"IF DB_ID('{name}') IS NOT NULL BEGIN ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}]; END";
        cmd.ExecuteNonQuery();
    }
}
