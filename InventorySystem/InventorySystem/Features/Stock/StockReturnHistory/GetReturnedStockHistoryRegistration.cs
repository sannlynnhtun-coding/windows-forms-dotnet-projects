using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockReturnHistory;

#region Related declarations

public static class GetReturnedStockHistoryRegistration
{
    public static IServiceCollection AddGetReturnedStockHistoryFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmListReturned>()
        .AddTransient<StockReturnHistoryGetReturnedStockHistoryService>();
}

#endregion
