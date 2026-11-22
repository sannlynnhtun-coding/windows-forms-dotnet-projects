using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.CalculateStockTotal;

#region Related declarations

public static class CalculateStockTotalRegistration
{
    public static IServiceCollection AddCalculateStockTotalFeature(this IServiceCollection services) => services.AddTransient<CalculateStockTotalService>();
}

#endregion
