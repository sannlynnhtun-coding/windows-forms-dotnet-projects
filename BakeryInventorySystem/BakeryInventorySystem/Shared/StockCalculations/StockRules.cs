using BakeryInventorySystem.Shared;
using System;

namespace BakeryInventorySystem.Shared.StockCalculations;

internal static class StockRules
{
    internal static Result<decimal> Total(string price, string quantity)
    {
        #region Validate input

        if (!decimal.TryParse(price, out var amount) || amount < 0 || !int.TryParse(quantity, out var qty) || qty <= 0)
            return Result<decimal>.ValidationError("Enter a valid price and positive whole quantity.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            return Result<decimal>.Success(checked(amount * qty));
        }
        catch (OverflowException)
        {
            return Result<decimal>.ValidationError("Total exceeds the supported range.");
        }

        #endregion
    }
}
