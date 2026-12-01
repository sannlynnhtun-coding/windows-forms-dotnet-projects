namespace PersonalExpenseBudget.Features.Enterprise.PersonalExpenseBudget;

public sealed record PersonalExpenseBudgetRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowPersonalExpenseBudgetRequest;

public sealed record ShowPersonalExpenseBudgetResponse(
    IReadOnlyList<PersonalExpenseBudgetRecordDto> Records);

public sealed record ExecutePersonalExpenseBudgetRequest(
    string RecordId,
    int Units);

public sealed record ExecutePersonalExpenseBudgetResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
