using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetReturnableStock;

#region Related declarations

public static class GetReturnableStockRegistration
{
    public static IServiceCollection AddGetReturnableStockFeature(this IServiceCollection services) => services.AddTransient<GetReturnableStockService>();
}

#endregion
