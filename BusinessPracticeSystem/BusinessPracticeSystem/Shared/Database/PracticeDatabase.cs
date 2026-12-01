using System.Text.Json;

using Shared;

namespace BusinessPracticeSystem.Shared.Database;

public sealed class PracticeDatabase(PracticeContext context)
{
    #region Configuration and diagnostic boundaries

    public PracticeContext Context
    {
        get;
    } = context;

    public WorkspacePaths Paths
    {
        get;
    } = new(context.Root, context.Workspace);

    public Action<string>? Checkpoint
    {
        get;
        set;
    }

    #endregion

    public Result<T> Read<T>(Func<TursoConnection, Result<T>> query, CancellationToken cancellationToken = default)
    {
        #region Read through a bounded dependency boundary

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var connection = Open();
            var result = query(connection);

            cancellationToken.ThrowIfCancellationRequested();

            return result;
        }
        catch (OperationCanceledException)
        {
            return Result<T>.BadRequestError("Read cancelled.");
        }
        catch (Exception ex) when (ex is IOException or TursoException or UnauthorizedAccessException or JsonException)
        {
            return Result<T>.SystemError("Practice data is unavailable. Check workspace setup and try again.");
        }

        #endregion
    }

    public TursoConnection Open()
    {
        #region Open only an existing marked practice database

        Paths.CheckContainedPath();

        if (!File.Exists(Paths.MarkerPath))
            throw new IOException("Create a marked practice workspace before using it.");

        var marker = JsonSerializer.Deserialize<PracticeMarker>(File.ReadAllText(Paths.MarkerPath));

        if (marker is null || marker.Host != PracticeContext.Host || marker.Workspace != Context.Workspace)
            throw new IOException("This directory is not the selected practice workspace.");

        if (!File.Exists(Paths.DatabasePath))
            throw new IOException("The practice database is missing.");

        var connection = TursoDatabase.TursoDb.CreateEmbeddedConnection(
            new SqliteConnectionStringBuilder
            {
                DataSource = Paths.DatabasePath,
                Mode = SqliteOpenMode.ReadWrite,
                DefaultTimeout = 5,
                Pooling = false
            }.ToString());

        try
        {
            connection.Open();

            connection.Apply(null, "PRAGMA foreign_keys=ON");

            connection.Apply(null, "PRAGMA busy_timeout=5000");

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }

        #endregion
    }
}
