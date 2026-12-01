using ContactAddressBook.Shared.Database;

namespace ContactAddressBook.Features.Enterprise.ContactAddressBook;

public sealed class ContactAddressBookShowContactAddressBookService
{
    private readonly ContactAddressBookDatabase _database;

    public ContactAddressBookShowContactAddressBookService(ContactAddressBookDatabase database)
    {
        _database = database;
    }

    public Result<ShowContactAddressBookResponse> ShowContactAddressBook(ShowContactAddressBookRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ContactAddressBookRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ContactAddressBookRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowContactAddressBookResponse>.Success(new ShowContactAddressBookResponse(records));
    }
}
