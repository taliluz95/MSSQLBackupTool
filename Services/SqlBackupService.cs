using System.Data;
using Microsoft.Data.SqlClient;
using MSSQLBackupTool.Models;

namespace MSSQLBackupTool.Services;

public class SqlConnectionSettings
{
    public string Server { get; set; } = string.Empty;
    public bool WindowsAuth { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public string BuildConnectionString(string database = "master")
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = Server,
            InitialCatalog = database,
            ConnectTimeout = 10,
            TrustServerCertificate = true
        };

        if (WindowsAuth)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = Username;
            builder.Password = Password;
        }

        return builder.ConnectionString;
    }
}

public class SqlBackupService
{
    private readonly SqlConnectionSettings _settings;

    public SqlBackupService(SqlConnectionSettings settings)
    {
        _settings = settings;
    }

    /// <summary>
    /// Tests the connection to the SQL Server instance.
    /// </summary>
    public async Task TestConnectionAsync(CancellationToken ct = default)
    {
        await using var conn = new SqlConnection(_settings.BuildConnectionString());
        await conn.OpenAsync(ct);
    }

    /// <summary>
    /// Fetches all online user databases (system databases are always excluded).
    /// </summary>
    public async Task<List<DatabaseItem>> GetDatabasesAsync(CancellationToken ct = default)
    {
        const string query = @"
SELECT
    d.name AS DbName,
    CAST(ISNULL(mf.size_mb, 0) AS FLOAT) * 8 / 1024 AS SizeMb
FROM sys.databases d
LEFT JOIN (
    SELECT database_id, SUM(size) AS size_mb
    FROM sys.master_files
    GROUP BY database_id
) mf ON mf.database_id = d.database_id
WHERE d.state = 0
  AND d.database_id > 4  -- excludes system databases (master, model, msdb, tempdb)
ORDER BY SizeMb DESC;";

        var result = new List<DatabaseItem>();

        await using var conn = new SqlConnection(_settings.BuildConnectionString());
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(query, conn);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            result.Add(new DatabaseItem
            {
                Name = reader.GetString(0),
                SizeMb = reader.IsDBNull(1) ? 0 : Math.Round(reader.GetDouble(1), 1),
                LastBackup = null, // only set once this app successfully backs the DB up in this session
                Status = "Idle"
            });
        }

        return result;
    }

    /// <summary>
    /// Runs a full backup of the given database to the destination .bak file path.
    /// </summary>
    public async Task BackupDatabaseAsync(string databaseName, string destinationBakPath, IProgress<string>? progress = null, CancellationToken ct = default)
    {
        var escapedDb = databaseName.Replace("]", "]]");
        var query = $@"
BACKUP DATABASE [{escapedDb}]
TO DISK = @DestPath
WITH FORMAT, INIT, STATS = 10;";

        await using var conn = new SqlConnection(_settings.BuildConnectionString());
        await conn.OpenAsync(ct);

        // SQL Server BACKUP raises InfoMessage events for STATS progress output.
        // We only want the "N percent processed" progress lines, not the noisy
        // per-file "Processed N pages for database..." messages.
        conn.InfoMessage += (_, e) =>
        {
            string msg = e.Message;
            bool isPageCountNoise = msg.Contains("Processed", StringComparison.OrdinalIgnoreCase)
                                     && msg.Contains("pages", StringComparison.OrdinalIgnoreCase);
            if (isPageCountNoise) return;

            progress?.Report($"[{databaseName}] {msg}");
        };

        await using var cmd = new SqlCommand(query, conn) { CommandTimeout = 0 }; // no timeout, backups can be long
        cmd.Parameters.Add(new SqlParameter("@DestPath", SqlDbType.NVarChar, 4000) { Value = destinationBakPath });

        progress?.Report($"[{databaseName}] Starting backup -> {destinationBakPath}");
        await cmd.ExecuteNonQueryAsync(ct);
        progress?.Report($"[{databaseName}] Backup completed.");
    }
}
