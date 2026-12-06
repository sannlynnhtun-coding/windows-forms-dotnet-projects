using System.Collections.Generic;

namespace CafePointOfSaleSystem.Features.Sales.Checkout;

#region AddCartItem contracts

public sealed record AddCartItemRequest(int ProductId, string Name, decimal? Price);

public sealed record AddCartItemResponse(decimal Total);

#endregion

#region RecordCafeSale contracts

public sealed record RecordCafeSaleItem(int ProductId);

public sealed record RecordCafeSaleRequest(IReadOnlyList<RecordCafeSaleItem> Items);

public sealed record RecordCafeSaleResponse(int TransactionId);

#endregion

#region RemoveCartItem contracts

public sealed record RemoveCartItemRequest(int Index);

public sealed record RemoveCartItemResponse(decimal Total);

#endregion

#region TakeCafePayment contracts

public sealed record TakeCafePaymentRequest(decimal AmountDue, string AmountPaid);

public sealed record TakeCafePaymentResponse(decimal Remaining, decimal Change, bool IsPaid);

#endregion
