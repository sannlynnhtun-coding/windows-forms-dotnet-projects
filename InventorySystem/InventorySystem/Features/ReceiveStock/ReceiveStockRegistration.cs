using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.ReceiveStock;

#region Related declarations

public static class ReceiveStockRegistration
{
    public static IServiceCollection AddReceiveStockFeature(this IServiceCollection services) => services.AddTransient<ReceiveStockService>();
}

#endregion
