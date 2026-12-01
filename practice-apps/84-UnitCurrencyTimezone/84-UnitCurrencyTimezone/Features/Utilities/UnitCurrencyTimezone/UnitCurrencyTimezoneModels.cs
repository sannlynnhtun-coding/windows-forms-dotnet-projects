namespace UnitCurrencyTimezone.Features.Utilities.UnitCurrencyTimezone;

public sealed record UnitCurrencyTimezoneRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowUnitCurrencyTimezoneRequest;

public sealed record ShowUnitCurrencyTimezoneResponse(
    IReadOnlyList<UnitCurrencyTimezoneRecordDto> Records);

public sealed record ExecuteUnitCurrencyTimezoneRequest(
    string RecordId,
    int Units);

public sealed record ExecuteUnitCurrencyTimezoneResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
