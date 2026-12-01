namespace LoanEMICalculator.Features.Enterprise.LoanEMICalculator;

public sealed record LoanEMICalculatorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowLoanEMICalculatorRequest;

public sealed record ShowLoanEMICalculatorResponse(
    IReadOnlyList<LoanEMICalculatorRecordDto> Records);

public sealed record ExecuteLoanEMICalculatorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteLoanEMICalculatorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
