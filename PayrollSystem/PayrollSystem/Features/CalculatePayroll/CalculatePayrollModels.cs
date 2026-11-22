namespace PayrollSystem.Features.CalculatePayroll;

#region Data contracts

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
