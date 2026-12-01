namespace EmployeePayrollPayslip.Features.Enterprise.EmployeePayrollPayslip;

public sealed record EmployeePayrollPayslipRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowEmployeePayrollPayslipRequest;

public sealed record ShowEmployeePayrollPayslipResponse(
    IReadOnlyList<EmployeePayrollPayslipRecordDto> Records);

public sealed record ExecuteEmployeePayrollPayslipRequest(
    string RecordId,
    int Units);

public sealed record ExecuteEmployeePayrollPayslipResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
