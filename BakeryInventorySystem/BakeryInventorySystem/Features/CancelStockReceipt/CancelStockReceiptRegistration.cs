using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.CancelStockReceipt;

#region Related declarations

public static class CancelStockReceiptRegistration
{
    public static IServiceCollection AddCancelStockReceiptFeature(this IServiceCollection services) => services.AddTransient<CancelStockReceiptService>();
}

#endregion
