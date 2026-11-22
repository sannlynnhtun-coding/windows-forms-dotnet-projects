namespace PizzaOrderingSystem.Features.TakePizzaPayment;

#region Data contracts

public sealed record TakePizzaPaymentRequest(
    string FirstName,
    string LastName,
    string Address,
    string PostalCode,
    string PaymentMethod,
    string AmountDue,
    string AmountPaid);

public sealed record TakePizzaPaymentResponse(decimal Change);

#endregion
