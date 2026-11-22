namespace CafePointOfSaleSystem.Features.TakeCafePayment;

#region Data contracts

public sealed record TakeCafePaymentRequest(decimal AmountDue, string AmountPaid);

public sealed record TakeCafePaymentResponse(decimal Remaining, decimal Change, bool IsPaid);

#endregion
