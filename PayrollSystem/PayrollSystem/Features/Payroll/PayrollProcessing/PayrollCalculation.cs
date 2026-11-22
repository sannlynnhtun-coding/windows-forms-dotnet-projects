using PayrollSystem.Shared;
using Shared;
using System;

namespace PayrollSystem.Features.Payroll.PayrollProcessing;

internal sealed record PayrollAmounts(
    decimal RateWage,
    decimal Overtime,
    decimal HolidayPay,
    decimal Gross,
    decimal Deductions,
    decimal Net);

internal static class PayrollCalculation
{
    internal static Result<PayrollAmounts> Calculate(params string[] inputs)
    {
        #region Prepare values

        decimal[] values = new decimal[11];

        #endregion

        #region Validate input

        if (inputs.Length != values.Length)
            return Result<PayrollAmounts>.InvalidDataError("Invalid payroll calculation inputs.");

        #endregion

        #region Process items

        for (int index = 0; index < values.Length; index++)
        {
            if (inputs[index].IsNullOrEmpty())
                continue;

            if (!decimal.TryParse(inputs[index], out values[index]))
                return Result<PayrollAmounts>.ValidationError("Enter valid payroll amounts.");
        }

        #endregion

        #region Execute operation and handle failures

        try
        {
            decimal wage = values[0] * values[1], overtime = values[0] / 8m * values[2], holiday = values[0] * values[3];
            decimal gross = wage + overtime + holiday;
            decimal deductions = values[4] + values[5] + values[6] + values[7] + values[8] + values[9] + values[10];

            return Result<PayrollAmounts>.Success(new(wage, overtime, holiday, gross, deductions, gross - deductions));
        }
        catch (OverflowException)
        {
            return Result<PayrollAmounts>.InvalidDataError("Payroll amounts are too large.");
        }

        #endregion
    }
}
