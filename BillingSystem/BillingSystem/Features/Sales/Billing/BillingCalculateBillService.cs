using System;
using System.Globalization;
using BillingSystem.Shared;

namespace BillingSystem.Features.Sales.Billing;

public sealed class BillingCalculateBillService(BillingPriceCatalog catalog)
{
    public Result<CalculateBillResponse> CalculateBill(CalculateBillRequest request)
    {
        #region Calculate Bill

        try
        {
            string[] inputs = [request.Latte, request.Mocha, request.Espresso, request.ValeCoffee, request.Cappuccino, request.AfricanCoffee, request.MilkTea, request.ChineseTea, request.CoffeeCake, request.RedVelvetCake, request.BlackForestCake, request.BostonCreamCake, request.LagosChocolateCake, request.KilburnChocolateCake, request.Cheesecake, request.RainbowCake];
            var quantities = new decimal[inputs.Length];

            for (int index = 0; index < inputs.Length; index++)
            {
                if (!decimal.TryParse(
                    inputs[index],
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out quantities[index])
                    || quantities[index] < 0)
                    return Result<CalculateBillResponse>.ValidationError(
                        "Enter a non-negative quantity for every item.");
            }

            var prices = catalog.LoadPrices();
            decimal drinks = 0, cakes = 0;

            for (int index = 0; index < quantities.Length; index++)
            {
                if (index < 8)
                    drinks += quantities[index] * prices[index];
                else
                    cakes += quantities[index] * prices[index];
            }

            if ((!decimal.TryParse(
                request.ServiceCharge,
                NumberStyles.Currency,
                CultureInfo.CurrentCulture,
                out decimal charge)
                && !decimal.TryParse(
                    request.ServiceCharge,
                    NumberStyles.Currency,
                    CultureInfo.GetCultureInfo("en-US"),
                    out charge))
                || charge < 0)
                return Result<CalculateBillResponse>.InvalidDataError("Enter a valid service charge.");

            decimal subtotal = drinks + cakes + charge;
            decimal tax = subtotal * 0.45m / 100m;

            return Result<CalculateBillResponse>.Success(new(drinks, cakes, charge, subtotal, tax, subtotal + tax));
        }
        catch (System.OverflowException)
        {
            return Result<CalculateBillResponse>.ValidationError("The total exceeds the supported range.");
        }

        catch (Exception ex)
        when (ex is SqliteException or System.IO.IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return Result<CalculateBillResponse>.SystemError("The billing price catalog is unavailable.");
        }

        #endregion
    }
}
