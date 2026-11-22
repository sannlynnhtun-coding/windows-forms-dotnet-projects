using System;

namespace HumanResourceManagementSystem.Shared;

internal static class PaymentRules
{
    internal static Result<decimal> Total(string basic, string incentive, string appraisal)
    {
        #region Total

        if (!decimal.TryParse(basic, out var a) || !decimal.TryParse(incentive, out var b)
            || !decimal.TryParse(appraisal, out var c))
            return Result<decimal>.ValidationError("Enter valid salary amounts.");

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
