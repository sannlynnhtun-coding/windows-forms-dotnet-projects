using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Shared.StockCalculations;

#region Related declarations

public static class CalculateStockTotalRegistration
{
    public static IServiceCollection AddCalculateStockTotalFeature(this IServiceCollection services) => services.AddTransient<StockCalculationsCalculateStockTotalService>();
}

#endregion
