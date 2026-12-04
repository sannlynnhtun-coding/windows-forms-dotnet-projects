namespace RestaurantPos.Features.Catalog.Menu;

#region Data contracts

public sealed record SaveMenuRequest(long Id, string Name, string Category, long PriceMinor, bool Available);

#endregion

public sealed record MenuSaveState(long Id,string Status);

public sealed record MenuSaveReply(long Id,string Message);
