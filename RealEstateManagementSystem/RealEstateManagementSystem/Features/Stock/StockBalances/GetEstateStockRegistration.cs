using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Stock.StockBalances;

#region Related declarations

public static class GetEstateStockRegistration
{
    public static IServiceCollection AddGetEstateStockFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.STOCKcs>()
        .AddTransient<StockBalancesGetEstateStockService>();
}

#endregion
