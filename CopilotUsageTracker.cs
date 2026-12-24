using Microsoft.Data.Sqlite;
using System.Globalization;

namespace CopilotUsageTracker;

struct UsageSnapshot {
    public DateTime TimeStamp;
    public DateTime ResetDate;
    public long TotalCreditsUsed;
}

class CopilotUsageTracker : IDisposable
{
    private SqliteConnection _conn;

    //-------------------------------------------------------------------------------------------------------------------------------------

    public CopilotUsageTracker(string databasePath) {
        var connBuilder = new SqliteConnectionStringBuilder {
            DataSource = databasePath
        };
        _conn = new SqliteConnection(connBuilder.ConnectionString);
        _conn.Open();

        using var initCommand = _conn.CreateCommand();
        initCommand.CommandText = """
            CREATE TABLE IF NOT EXISTS Usage (
                TimeStamp TEXT NOT NULL,
                ResetDate TEXT NOT NULL,
                TotalCreditsUsed INTEGER NOT NULL
            );
            """;
        initCommand.ExecuteNonQuery();
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    public void Update(CopilotUsage usage) {
        var totalCreditsUsed =
            usage.QuotaSnapshots.Chat.CreditsUsed +
            usage.QuotaSnapshots.Completions.CreditsUsed +
            usage.QuotaSnapshots.PremiumInteractions.CreditsUsed;

        using var command = _conn.CreateCommand();
        command.CommandText = """
            INSERT INTO Usage (TimeStamp, ResetDate, TotalCreditsUsed)
            VALUES ($timestamp, $resetDate, $totalCreditsUsed);
            """;
        command.Parameters.AddWithValue("$timestamp", usage.QuotaSnapshots.PremiumInteractions.TimestampUtc.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$resetDate", usage.QuotaResetDate.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$totalCreditsUsed", totalCreditsUsed);
        command.ExecuteNonQuery();
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    public UsageSnapshot? GetLatest() {
        using var command = _conn.CreateCommand();
        command.CommandText = """
            SELECT TimeStamp, ResetDate, TotalCreditsUsed
            FROM Usage
            ORDER BY rowid DESC
            LIMIT 1;
            """;
        using var reader = command.ExecuteReader(System.Data.CommandBehavior.SingleRow);
        if (!reader.Read()) {
            return null;
        }

        return new UsageSnapshot {
            TimeStamp = reader.GetDateTime(0),
            ResetDate = reader.GetDateTime(1),
            TotalCreditsUsed = reader.GetInt64(2)
        };
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    public void Dispose() {
        _conn.Dispose();
    }
}
