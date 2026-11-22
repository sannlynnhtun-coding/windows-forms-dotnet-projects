using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Stock.StockReceipts;

#region Related declarations

public static class CancelStockReceiptRegistration
{
    public static IServiceCollection AddCancelStockReceiptFeature(this IServiceCollection services) => services.AddTransient<StockReceiptsCancelStockReceiptService>();
}

#endregion
