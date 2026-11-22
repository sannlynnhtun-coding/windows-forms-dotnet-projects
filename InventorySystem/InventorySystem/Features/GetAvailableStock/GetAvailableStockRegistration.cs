using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetAvailableStock;

#region Related declarations

public static class GetAvailableStockRegistration
{
    public static IServiceCollection AddGetAvailableStockFeature(this IServiceCollection services) => services.AddTransient<GetAvailableStockService>();
}

#endregion
