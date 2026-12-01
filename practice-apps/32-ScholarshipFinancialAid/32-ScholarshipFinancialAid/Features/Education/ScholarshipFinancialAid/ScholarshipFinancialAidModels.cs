namespace ScholarshipFinancialAid.Features.Education.ScholarshipFinancialAid;

public sealed record ScholarshipFinancialAidRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowScholarshipFinancialAidRequest;

public sealed record ShowScholarshipFinancialAidResponse(
    IReadOnlyList<ScholarshipFinancialAidRecordDto> Records);

public sealed record ExecuteScholarshipFinancialAidRequest(
    string RecordId,
    int Units);

public sealed record ExecuteScholarshipFinancialAidResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
