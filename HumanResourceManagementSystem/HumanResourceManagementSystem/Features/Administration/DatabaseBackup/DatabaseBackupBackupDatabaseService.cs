using Shared;
using System;
using System.Data;
using System.Linq;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Administration.DatabaseBackup;

public sealed class DatabaseBackupBackupDatabaseService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<BackupDatabaseResponse> BackupDatabase(BackupDatabaseRequest request)
    {
        #region Validate input

        if (request.Folder.IsNullOrEmpty())
            return Result<BackupDatabaseResponse>.ValidationError("Select a backup folder.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            System.IO.Directory.CreateDirectory(request.Folder);

            var path = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(
                request.Folder,
                clock.GetLocalNow().ToString("ddMMyyyy_HHmmss") + ".db"));

            if (System.IO.File.Exists(path))
                return Result<BackupDatabaseResponse>.DuplicateRecordError("A backup already exists at this path.");

            var source = connection.DataSource;

            if (Uri.TryCreate(source, UriKind.Absolute, out var uri) && !uri.IsFile)
                return Result<BackupDatabaseResponse>.InvalidDataError(
                    "Use the Turso dashboard to back up a hosted database.");

            // Turso requires a quoted literal for VACUUM INTO.
            var escapedPath = path.Replace("'", "''");

            connection.Execute($"VACUUM INTO '{escapedPath}'", commandTimeout: 120);

            return Result<BackupDatabaseResponse>.Success(new(path), "Database backed up to " + path);
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<BackupDatabaseResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<BackupDatabaseResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
