using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.ReceiveStock;

#region Related declarations

public static class ReceiveStockRegistration
{
    public static IServiceCollection AddReceiveStockFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmStockin>()
        .AddTransient<ReceiveStockService>();
}

#endregion
