using LibraryManagementBook.Shared.Database;

namespace LibraryManagementBook.Features.Education.LibraryManagementBook;

public sealed class LibraryManagementBookShowLibraryManagementBookService
{
    private readonly LibraryManagementBookDatabase _database;

    public LibraryManagementBookShowLibraryManagementBookService(LibraryManagementBookDatabase database)
    {
        _database = database;
    }

    public Result<ShowLibraryManagementBookResponse> ShowLibraryManagementBook(ShowLibraryManagementBookRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<LibraryManagementBookRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new LibraryManagementBookRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowLibraryManagementBookResponse>.Success(new ShowLibraryManagementBookResponse(records));
    }
}
