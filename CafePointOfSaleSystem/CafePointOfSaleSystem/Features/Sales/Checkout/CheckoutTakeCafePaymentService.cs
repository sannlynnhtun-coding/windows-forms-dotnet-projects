using System;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Sales.Checkout;

public sealed class CheckoutTakeCafePaymentService
{
    public Result<TakeCafePaymentResponse> TakeCafePayment(TakeCafePaymentRequest request)
    {
        #region Validate input

        if (request.AmountDue <= 0)
            return Result<TakeCafePaymentResponse>.InvalidDataError("Nothing to pay!");

        if (!decimal.TryParse(request.AmountPaid, out var paid) || paid <= 0)
            return Result<TakeCafePaymentResponse>.ValidationError("Fill out a valid given amount");

        #endregion

        #region Return operation result

        return Result<TakeCafePaymentResponse>.Success(
            new(
            Math.Max(request.AmountDue - paid, 0),
            Math.Max(
                paid - request.AmountDue,
                0),
            paid >= request.AmountDue));

        #endregion
    }
}
