using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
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

            string path = System.IO.Path.Combine(
                request.Folder,
                clock.GetLocalNow().ToString("ddMMyyyy_HHmmss") + ".bak");
            using var command = connection.CreateSqlCommand(
                null,
                "BACKUP DATABASE [HRMS_DB] TO DISK=@path",
                ("@path", path));
            command.CommandTimeout = 120;

            command.ExecuteNonQuery();

            return Result<BackupDatabaseResponse>.Success(new(path), "Database backed up to " + path);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
