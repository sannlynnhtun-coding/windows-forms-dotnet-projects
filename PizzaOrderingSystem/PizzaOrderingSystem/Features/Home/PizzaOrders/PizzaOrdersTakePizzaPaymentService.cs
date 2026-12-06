using Shared;
using System.Globalization;
using PizzaOrderingSystem.Shared;

namespace PizzaOrderingSystem.Features.Ordering.PizzaOrders;

public sealed class PizzaOrdersTakePizzaPaymentService
{
    public Result<TakePizzaPaymentResponse> TakePizzaPayment(TakePizzaPaymentRequest request)
    {
        #region Validate input

        if (request.FirstName.IsNullOrEmpty() || request.LastName.IsNullOrEmpty()
            || request.Address.IsNullOrEmpty()
            || request.PostalCode.IsNullOrEmpty()
            || request.PaymentMethod.IsNullOrEmpty()
            || request.AmountPaid.IsNullOrEmpty())
            return Result<TakePizzaPaymentResponse>.ValidationError("Please fill in required fields");

        if (!decimal.TryParse(request.AmountDue, NumberStyles.Currency, CultureInfo.CurrentCulture, out var due)
            || due < 0
            || !decimal.TryParse(request.AmountPaid, NumberStyles.Currency, CultureInfo.CurrentCulture, out var paid)
            || paid < 0)
            return Result<TakePizzaPaymentResponse>.InvalidDataError("Enter valid payment amounts.");

        #endregion

        #region Prepare response

        var response = new TakePizzaPaymentResponse(paid - due);

        #endregion

        #region Return operation result

        return paid < due ? Result<TakePizzaPaymentResponse>.ValidationError("Please pay your balance", response) : Result<TakePizzaPaymentResponse>.Success(
            response);

        #endregion
    }
}
