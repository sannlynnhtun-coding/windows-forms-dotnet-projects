using Shared;
using System;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

internal sealed record LoanFee(decimal Total, decimal Change);

internal static class OverdueFeePolicy
{
    internal static Result<LoanFee> Fee(string hours, string interval, string amount, string tendered)
    {
        #region Validate input

        if (!int.TryParse(hours, out int totalHours) || totalHours < 0 || !int.TryParse(interval, out int period)
            || period <= 0
            || !decimal.TryParse(amount, out decimal rate)
            || rate < 0)
            return Result<LoanFee>.ValidationError(
                "Enter valid overdue hours, a positive charge interval, and a non-negative rate.");

        #endregion

        #region Prepare paid

        decimal paid = 0;

        #endregion

        #region Validate input

        if (!tendered.IsNullOrEmpty() && (!decimal.TryParse(tendered, out paid) || paid < 0))
            return Result<LoanFee>.InvalidDataError("Enter a valid tendered amount.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            decimal total = (totalHours / period) * rate;

            return Result<LoanFee>.Success(new(total, paid - total));
        }
        catch (OverflowException)
        {
            return Result<LoanFee>.InvalidDataError("Payment amounts are too large.");
        }

        #endregion
    }
}
