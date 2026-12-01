using SQLDatabaseBackup.Shared.Database;

namespace SQLDatabaseBackup.Features.Utilities.SQLDatabaseBackup;

public sealed class SQLDatabaseBackupShowSQLDatabaseBackupService
{
    private readonly SQLDatabaseBackupDatabase _database;

    public SQLDatabaseBackupShowSQLDatabaseBackupService(SQLDatabaseBackupDatabase database)
    {
        _database = database;
    }

    public Result<ShowSQLDatabaseBackupResponse> ShowSQLDatabaseBackup(ShowSQLDatabaseBackupRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<SQLDatabaseBackupRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new SQLDatabaseBackupRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowSQLDatabaseBackupResponse>.Success(new ShowSQLDatabaseBackupResponse(records));
    }
}
