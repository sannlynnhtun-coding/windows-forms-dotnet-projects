using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Catalog.Items;

#region Related declarations

public static class ReceiveStockRegistration
{
    public static IServiceCollection AddReceiveStockFeature(this IServiceCollection services) => services.AddTransient<ItemsReceiveStockService>();
}

#endregion
