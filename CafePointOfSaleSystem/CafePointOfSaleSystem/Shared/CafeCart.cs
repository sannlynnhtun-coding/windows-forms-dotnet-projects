using System.ComponentModel;
using System.Linq;


namespace CafePointOfSaleSystem.Shared;

#region Data contracts

internal sealed record CatalogProduct(int Id, string Name, decimal? Price);

public sealed record CafeCartLine(int ProductId, string Name, decimal Price);

public sealed class CafeCart
{
    public BindingList<CafeCartLine> Items
    {
        get;
    } = new();

    public decimal Total => Items.Sum(item => item.Price);
}

#endregion
