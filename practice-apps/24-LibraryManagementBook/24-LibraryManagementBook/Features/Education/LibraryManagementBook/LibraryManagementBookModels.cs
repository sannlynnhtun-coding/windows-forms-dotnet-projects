namespace LibraryManagementBook.Features.Education.LibraryManagementBook;

public sealed record LibraryManagementBookRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowLibraryManagementBookRequest;

public sealed record ShowLibraryManagementBookResponse(
    IReadOnlyList<LibraryManagementBookRecordDto> Records);

public sealed record ExecuteLibraryManagementBookRequest(
    string RecordId,
    int Units);

public sealed record ExecuteLibraryManagementBookResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
