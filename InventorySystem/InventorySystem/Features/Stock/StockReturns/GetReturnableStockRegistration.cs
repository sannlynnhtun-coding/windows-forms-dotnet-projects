using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockReturns;

#region Related declarations

public static class GetReturnableStockRegistration
{
    public static IServiceCollection AddGetReturnableStockFeature(this IServiceCollection services) => services.AddTransient<StockReturnsGetReturnableStockService>();
}

#endregion
