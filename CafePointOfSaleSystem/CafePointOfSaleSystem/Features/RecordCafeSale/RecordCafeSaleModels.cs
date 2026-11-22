using System.Collections.Generic;


namespace CafePointOfSaleSystem.Features.RecordCafeSale;

#region Data contracts

public sealed record RecordCafeSaleItem(int ProductId);

public sealed record RecordCafeSaleRequest(IReadOnlyList<RecordCafeSaleItem> Items);

public sealed record RecordCafeSaleResponse(int TransactionId);

#endregion
