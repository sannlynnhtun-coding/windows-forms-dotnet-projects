namespace RestaurantPos.Shared.MenuCatalog;

#region Data contracts

public sealed record MenuRow(long Id, string Name, string Category, long PriceMinor, long Available);

#endregion
