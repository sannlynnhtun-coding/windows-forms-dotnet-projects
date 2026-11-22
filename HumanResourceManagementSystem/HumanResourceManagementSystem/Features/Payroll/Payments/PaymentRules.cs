using HumanResourceManagementSystem.Shared;
using System;

namespace HumanResourceManagementSystem.Features.Payroll.Payments;

internal static class PaymentRules
{
    internal static Result<decimal> Total(string basic, string incentive, string appraisal)
    {
        #region Validate input

        if (!decimal.TryParse(basic, out var a) || !decimal.TryParse(incentive, out var b)
            || !decimal.TryParse(appraisal, out var c))
            return Result<decimal>.ValidationError("Enter valid salary amounts.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            return Result<decimal>.Success(checked(a + b + c));
        }
        catch (OverflowException)
        {
            return Result<decimal>.ValidationError("Salary exceeds the supported range.");
        }

        #endregion
    }
}
