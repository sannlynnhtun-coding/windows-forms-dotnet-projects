using System.Data;
using System;

namespace PayrollSystem.Features.Payroll.PayrollProcessing;

#region CalculatePayroll contracts

public sealed record CalculatePayrollRequest(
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
    string Deduction4);

public sealed record CalculatePayrollResponse(
    decimal RateWage,
    decimal Overtime,
    decimal HolidayPay,
    decimal Gross,
    decimal Deductions,
    decimal Net);

#endregion

#region GetNextPayrollNumber contracts

public sealed record GetNextPayrollNumberRequest();

public sealed record GetNextPayrollNumberResponse(string TransactionId);

#endregion

#region GetPayrollEmployee contracts

public sealed record GetPayrollEmployeeRequest(string Code);

public sealed record GetPayrollEmployeeResponse(DataTable Table);

#endregion

#region GetPayrollHistory contracts

public sealed record GetPayrollHistoryRequest(string Search);

public sealed record GetPayrollHistoryResponse(DataTable Table);

#endregion

#region SavePayroll contracts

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
