using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Stock.StockReceipts;

#region Related declarations

public static class ReceiveStockRegistration
{
    public static IServiceCollection AddReceiveStockFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmStockin>()
        .AddTransient<StockReceiptsReceiveStockService>();
}

#endregion
