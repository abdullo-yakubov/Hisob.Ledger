using System.Reflection;
using Npgsql;

namespace Hisob.Ledger.PostgreSql;

/// <summary>
/// Applies embedded SQL migrations (Schema/*.sql) in name order.
/// Each script runs once, in its own transaction, and is recorded in <c>ledger.schema_migrations</c>.
/// </summary>
public static class LedgerSchema
{
    private const string ResourcePrefix = "Hisob.Ledger.Schema.";

    // Serializes concurrent migrators (e.g. two app instances starting at once).
    private const long AdvisoryLockKey = 0x4C45444745520001; // "LEDGER" + 1

    /// <summary>Creates or upgrades the <c>ledger</c> schema. Safe to call on every startup.</summary>
    public static async Task ApplyAsync(NpgsqlDataSource dataSource, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dataSource);

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        await ExecuteAsync(connection, null, $"SELECT pg_advisory_lock({AdvisoryLockKey})", cancellationToken);
        try
        {
            await ExecuteAsync(connection, null, """
                CREATE SCHEMA IF NOT EXISTS ledger;
                CREATE TABLE IF NOT EXISTS ledger.schema_migrations (
                    name        text        PRIMARY KEY,
                    applied_at  timestamptz NOT NULL DEFAULT now()
                );
                """, cancellationToken);

            foreach (var (name, sql) in LoadScripts())
            {
                await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

                await using (var check = new NpgsqlCommand(
                    "SELECT 1 FROM ledger.schema_migrations WHERE name = $1", connection, transaction))
                {
                    check.Parameters.AddWithValue(name);
                    if (await check.ExecuteScalarAsync(cancellationToken) is not null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        continue;
                    }
                }

                await ExecuteAsync(connection, transaction, sql, cancellationToken);

                await using (var record = new NpgsqlCommand(
                    "INSERT INTO ledger.schema_migrations (name) VALUES ($1)", connection, transaction))
                {
                    record.Parameters.AddWithValue(name);
                    await record.ExecuteNonQueryAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            }
        }
        finally
        {
            await ExecuteAsync(connection, null, $"SELECT pg_advisory_unlock({AdvisoryLockKey})", CancellationToken.None);
        }
    }

    internal static IReadOnlyList<(string Name, string Sql)> LoadScripts()
    {
        var assembly = typeof(LedgerSchema).Assembly;

        return assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith(ResourcePrefix, StringComparison.Ordinal)
                        && n.EndsWith(".sql", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .Select(n => (n[ResourcePrefix.Length..], Read(assembly, n)))
            .ToList();
    }

    private static string Read(Assembly assembly, string resourceName)
    {
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static async Task ExecuteAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        string sql,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
