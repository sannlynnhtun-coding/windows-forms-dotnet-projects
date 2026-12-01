namespace SQLDatabaseBackup.Features.Utilities.SQLDatabaseBackup;

public sealed record SQLDatabaseBackupRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowSQLDatabaseBackupRequest;

public sealed record ShowSQLDatabaseBackupResponse(
    IReadOnlyList<SQLDatabaseBackupRecordDto> Records);

public sealed record ExecuteSQLDatabaseBackupRequest(
    string RecordId,
    int Units);

public sealed record ExecuteSQLDatabaseBackupResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
