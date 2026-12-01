using Shared;
using System.Text.Json;

namespace BusinessPracticeSystem.Shared.Database;

public sealed record SchemaOutcome(string DirectoryPath, int Version);

public sealed record PracticeMarker(string Host, string Workspace, string BranchId, int FixtureVersion);

public sealed class PracticeSchema(PracticeDatabase database)
{
    #region Schema resource ownership

    public static string[] Scripts() => typeof(PracticeSchema)
        .Assembly
        .GetManifestResourceNames()
        .Where(name => name.Contains(".Shared.Database.Schema.") && name.EndsWith(".sql"))
        .OrderBy(name => name, StringComparer.Ordinal)
        .ToArray();

    public static void ValidateConfiguration()
    {
        if (Scripts().Length != 5)
            throw new InvalidOperationException("All five reviewed practice schema scripts must be embedded.");
    }

    #endregion

    public Result<SchemaOutcome> Create(CancellationToken cancellationToken = default)
    {
        #region Validate a fresh target without overwriting data

        var paths = database.Paths;

        paths.CheckContainedPath();

        if (Directory.Exists(paths.DirectoryPath))
            return Result<SchemaOutcome>.DuplicateRecordError(
                "Workspace already exists. Use a new name or confirmed Reset.");

        #endregion

        #region Create and apply the initial schema atomically

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateConfiguration();

            Directory.CreateDirectory(paths.DirectoryPath);

            using var connection = TursoDatabase.TursoDb.CreateEmbeddedConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = paths.DatabasePath,
                    Mode = SqliteOpenMode.ReadWriteCreate,
                    Pooling = false,
                    DefaultTimeout = 5
                }.ToString());

            connection.Open();

            connection.Apply(null, "PRAGMA foreign_keys=ON");

            connection.Apply(null, "PRAGMA journal_mode=WAL");

            using var transaction = connection.BeginTransaction();

            ApplyScripts(connection, transaction, 0, cancellationToken);

            connection.Apply(
                transaction,
                "INSERT INTO PracticeMarker(Host,Workspace,BranchId,FixtureVersion) VALUES(@host,@workspace,@branch,1)",
                ("@host", PracticeContext.Host),
                ("@workspace", database.Context.Workspace),
                ("@branch", database.Context.BranchId));

            cancellationToken.ThrowIfCancellationRequested();

            database.Checkpoint?.Invoke("BeforeSchemaCommit");

            transaction.Commit();

            var marker = new PracticeMarker(
                PracticeContext.Host,
                database.Context.Workspace,
                database.Context.BranchId,
                1);

            File.WriteAllText(paths.MarkerPath, JsonSerializer.Serialize(marker));

            return Result<SchemaOutcome>.Success(new(paths.DirectoryPath, 5), "Practice schema created.");
        }
        catch (OperationCanceledException)
        {
            return Result<SchemaOutcome>.BadRequestError(
                "Workspace creation cancelled; incomplete data was not marked usable.");
        }
        catch (Exception ex)
        when (ex is IOException or TursoException or InvalidOperationException or UnauthorizedAccessException)
        {
            return Result<SchemaOutcome>.SystemError(
                "Could not create practice workspace. Use a new workspace name and check permissions.");
        }

        #endregion
    }

    public Result<SchemaOutcome> Upgrade(CancellationToken cancellationToken = default)
    {
        #region Back up the marked workspace before an atomic upgrade

        try
        {
            using var connection = database.Open();
            var version = connection.Number(null, "SELECT COALESCE(MAX(Version),0) FROM SchemaVersion");

            if (version > Scripts().Length)
                return Result<SchemaOutcome>.InvalidDataError("Workspace was created by a newer application.");

            if (version == Scripts().Length)
                return Result<SchemaOutcome>.Success(new(database.Paths.DirectoryPath, (int)version));

            var backupPath = Path.Combine(
                database.Paths.DirectoryPath,
                "before-upgrade-" + Guid.NewGuid().ToString("N") + ".db");

            // Turso requires a SQL string literal for VACUUM INTO.
            var escapedPath = backupPath.Replace("'", "''");

            connection.Apply(null, $"VACUUM INTO '{escapedPath}'");

            using var transaction = connection.BeginTransaction();

            ApplyScripts(connection, transaction, (int)version, cancellationToken);

            database.Checkpoint?.Invoke("BeforeSchemaCommit");

            cancellationToken.ThrowIfCancellationRequested();

            transaction.Commit();

            return Result<SchemaOutcome>.Success(new(database.Paths.DirectoryPath, Scripts().Length));
        }
        catch (OperationCanceledException)
        {
            return Result<SchemaOutcome>.BadRequestError("Upgrade cancelled. Existing data is unchanged.");
        }
        catch (Exception ex) when (ex is IOException or TursoException or UnauthorizedAccessException)
        {
            return Result<SchemaOutcome>.SystemError(
                "Upgrade failed; the transaction was rolled back and backup retained.");
        }

        #endregion
    }

    private static void ApplyScripts(
        TursoConnection connection,
        DbTransaction transaction,
        int version,
        CancellationToken cancellationToken)
    {
        #region Apply each new reviewed schema script in order

        var scripts = Scripts();

        for (var index = version; index < scripts.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var stream = typeof(PracticeSchema).Assembly.GetManifestResourceStream(scripts[index]);

            if (stream is null)
                throw new IOException("Schema resource not found.");

            using var reader = new StreamReader(stream);
            var statements = reader.ReadToEnd().Split(
                "-- statement",
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var statement in statements)
                connection.Apply(transaction, statement);

            connection.Apply(
                transaction,
                "INSERT INTO SchemaVersion(Version,AppliedAt) VALUES(@version,@time)",
                ("@version", index + 1),
                ("@time", DateTimeOffset.UtcNow.ToString("O")));
        }

        #endregion
    }
}
