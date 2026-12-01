namespace ContactAddressBook.Features.Enterprise.ContactAddressBook;

public sealed record ContactAddressBookRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowContactAddressBookRequest;

public sealed record ShowContactAddressBookResponse(
    IReadOnlyList<ContactAddressBookRecordDto> Records);

public sealed record ExecuteContactAddressBookRequest(
    string RecordId,
    int Units);

public sealed record ExecuteContactAddressBookResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
