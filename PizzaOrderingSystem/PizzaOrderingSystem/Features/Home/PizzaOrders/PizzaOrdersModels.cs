using System.Collections.Generic;

namespace PizzaOrderingSystem.Features.Ordering.PizzaOrders;

#region QuotePizzaOrder contracts

public sealed record QuotePizzaOrderDrink(string Description, string Quantity);

public sealed record QuotePizzaOrderExistingLine(string Description, string Quantity, string Price);

public sealed record QuotePizzaOrderRequest(
    int? PizzaSize,
    string Crust,
    IReadOnlyList<string> Toppings,
    IReadOnlyList<QuotePizzaOrderDrink> Drinks,
    IReadOnlyList<string> Extras,
    IReadOnlyList<QuotePizzaOrderExistingLine> ExistingLines);

public sealed record QuotePizzaOrderItem(string Description, string Quantity, decimal Price);

public sealed record QuotePizzaOrderResponse(
    IReadOnlyList<QuotePizzaOrderItem> Items,
    decimal SubTotal,
    decimal Tax,
    decimal Total);

#endregion

#region TakePizzaPayment contracts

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
