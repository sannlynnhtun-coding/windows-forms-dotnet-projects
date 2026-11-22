using Shared;
using System;

namespace LibraryManagementSystem.Shared;

internal sealed record LoanFee(decimal Total, decimal Change);

internal static class LoanRules
{
    internal static Result<DateTime> DueDate(string purpose, DateTime now) => purpose switch
    {
        "Photocopy" => Result<DateTime>.Success(now.AddMinutes(30)),
        "Research" => Result<DateTime>.Success(now.Date.AddHours(now.Hour < 12 ? 11 : 17).AddMinutes(30)),
        "Overnight" => Result<DateTime>.Success(now.AddHours(24)),
        _ => Result<DateTime>.ValidationError("Please choose your purpose.")
    };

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

        #region Prepare operation data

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
