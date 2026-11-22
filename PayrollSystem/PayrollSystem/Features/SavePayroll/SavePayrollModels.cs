using System;
using System.Data;


namespace PayrollSystem.Features.SavePayroll;

#region Data contracts

public sealed record SavePayrollRequest(
    string Code,
    string TransactionId,
    string DailyRate,
    string Days,
    string OvertimeHours,
    string HolidayDays,
    string CashAdvance,
    string Philhealth,
    string Pagibig,
    string Deduction1,
    string Deduction2,
    string Deduction3,
    string Deduction4,
    string BreadVale,
    string DeductionName1,
    string DeductionName2,
    string DeductionName3,
    string DeductionName4,
    string Remarks);

public sealed record SavePayrollResponse(string TransactionId);

#endregion
