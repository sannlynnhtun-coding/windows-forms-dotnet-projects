namespace RestaurantPos.Features.Service.Orders;

#region Data contracts

public sealed record TableRow(long Id, string Name);

public sealed record OrderRow(long Id, long? TableId, string Status, string OpenedAt);

public sealed record LineRow(
    long Id,
    long OrderId,
    long MenuId,
    string Name,
    long PriceMinor,
    long Quantity,
    string Notes,
    string Status);

public sealed record OrderView(OrderRow Order, IReadOnlyList<LineRow> Lines, long TotalMinor);

public sealed record WorkspaceView(
    IReadOnlyList<TableRow> Tables,
    IReadOnlyList<MenuRow> Menu,
    IReadOnlyList<OrderRow> OpenOrders);

public sealed record ActionReply(long Id, string Message);

public sealed record OpenOrderRequest(long? TableId);

public sealed record AddItemRequest(long OrderId, long MenuId, int Quantity, string Notes);

public sealed record SendOrderRequest(long OrderId);

public sealed record CancelOrderRequest(long OrderId);

public sealed record VoidItemRequest(long LineId, string Reason);

public sealed record PayOrderRequest(long OrderId, long TenderedMinor);

public sealed record OpenPlan(OrderRow? Existing);

public sealed record OperationState(long Id, string Status);

public sealed record PaymentPlan(long TotalMinor, ReceiptRow? Existing);

#endregion
