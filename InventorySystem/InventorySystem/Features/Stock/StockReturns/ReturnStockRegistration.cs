using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockReturns;

#region Related declarations

public static class ReturnStockRegistration
{
    public static IServiceCollection AddReturnStockFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmReturn>()
        .AddTransient<StockReturnsReturnStockService>();
}

#endregion
