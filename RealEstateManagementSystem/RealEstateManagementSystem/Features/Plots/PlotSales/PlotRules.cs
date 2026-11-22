using RealEstateManagementSystem.Shared;
using Shared;
using System;

namespace RealEstateManagementSystem.Features.Plots.PlotSales;

internal sealed record PlotAmounts(int Size, int Rate, int Total, int Booking, int Agreement, int Paid, int Balance);

internal static class PlotRules
{
    internal static Result<PlotAmounts> Calculate(string size, string rate, string booking, string agreement)
    {
        #region Validate input

        if (!int.TryParse(size, out int area) || area <= 0 || !int.TryParse(rate, out int price) || price < 0
            || !int.TryParse(booking.IsNullOrEmpty() ? "0" : booking, out int deposit)
            || deposit < 0
            || !int.TryParse(agreement.IsNullOrEmpty() ? "0" : agreement, out int agreed)
            || agreed < 0)
            return Result<PlotAmounts>.ValidationError("Enter a positive plot size and valid whole amounts.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            int total = checked(area * price), paid = checked(deposit + agreed);

            return paid > total ? Result<PlotAmounts>.ValidationError(
                "Booking and agreement payments exceed the plot total.") : Result<PlotAmounts>.Success(
                new(
                area,
                price,
                total,
                deposit,
                agreed,
                paid,
                total - paid));
        }
        catch (OverflowException)
        {
            return Result<PlotAmounts>.ValidationError("Plot amount exceeds the database range.");
        }

        #endregion
    }
}
