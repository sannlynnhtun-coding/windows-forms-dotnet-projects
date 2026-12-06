namespace WarehouseControl.Features.Catalog.Locations;

#region Location maintenance contracts

public sealed record SaveLocationRequest(bool IsNew, string Code, string Name, bool Active);

#endregion
