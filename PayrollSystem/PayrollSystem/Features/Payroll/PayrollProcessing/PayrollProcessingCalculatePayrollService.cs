using PayrollSystem.Shared;

namespace PayrollSystem.Features.Payroll.PayrollProcessing;

public sealed class PayrollProcessingCalculatePayrollService
{
    public Result<CalculatePayrollResponse> CalculatePayroll(CalculatePayrollRequest request)
    {
        #region Prepare result

        var result = PayrollCalculation.Calculate(
            request.DailyRate,
            request.Days,
            request.OvertimeHours,
            request.HolidayDays,
            request.CashAdvance,
            request.Philhealth,
            request.Pagibig,
            request.Deduction1,
            request.Deduction2,
            request.Deduction3,
            request.Deduction4);

        #endregion

        #region Check operation result

        if (!result.IsSuccess)
            return Result<CalculatePayrollResponse>.ValidationError(result.Message);

        #endregion

        #region Prepare amounts

        var amounts = result.Data;

        #endregion

        #region Return operation result

        return Result<CalculatePayrollResponse>.Success(
            new(
            amounts.RateWage,
            amounts.Overtime,
            amounts.HolidayPay,
            amounts.Gross,
            amounts.Deductions,
            amounts.Net));

        #endregion
    }
}
