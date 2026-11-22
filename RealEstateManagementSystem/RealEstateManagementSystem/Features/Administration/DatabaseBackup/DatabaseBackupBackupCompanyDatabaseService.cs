using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Administration.DatabaseBackup;

public sealed class DatabaseBackupBackupCompanyDatabaseService(TimeProvider clock)
{
    public Result<BackupCompanyDatabaseResponse> BackupCompanyDatabase(BackupCompanyDatabaseRequest request)
    {
        #region Validate input

        if (!request.CompanyName.IsValidCompanyName() || request.Drives is null || request.Drives.Count == 0)
            return Result<BackupCompanyDatabaseResponse>.ValidationError("Choose a company and backup drive.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            var source = new System.Data.OleDb.OleDbConnectionStringBuilder(request.ConnectionString).DataSource;

            if (!System.IO.File.Exists(source))
                return Result<BackupCompanyDatabaseResponse>.NotFoundError("Company database was not found.");

            var destinations = new System.Collections.Generic.List<string>();

            foreach (string drive in request.Drives)
            {
                if (drive is not ("E" or "F" or "G" or "H" or "I" or "J"))
                    return Result<BackupCompanyDatabaseResponse>.ValidationError("Choose a supported backup drive.");

                string folder = System.IO.Path.Combine(
                    drive + @":\RealEstateManagementSystem",
                    "BACKUPDATA" + clock.GetLocalNow().ToString("d_M_yyyy"),
                    request.CompanyName);

                System.IO.Directory.CreateDirectory(folder);

                string destination = System.IO.Path.Combine(folder, "accountmanagement.mdb");

                System.IO.File.Copy(source, destination, false);

                destinations.Add(destination);
            }

            return Result<BackupCompanyDatabaseResponse>.Success(new(destinations), "Backup completed.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<BackupCompanyDatabaseResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<BackupCompanyDatabaseResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
