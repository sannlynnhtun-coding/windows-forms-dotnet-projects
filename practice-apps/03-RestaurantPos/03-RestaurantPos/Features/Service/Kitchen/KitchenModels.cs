namespace RestaurantPos.Features.Service.Kitchen;

#region Data contracts

public sealed record KitchenTicket(
    long Id,
    long OrderId,
    string Location,
    string Name,
    long Quantity,
    string Notes,
    string Status);

public sealed record AdvanceKitchenRequest(long LineId, string ExpectedStatus);

#endregion

public sealed record KitchenAdvanceState(long Id,string Status);

public sealed record KitchenAdvanceReply(long Id,string Message);
