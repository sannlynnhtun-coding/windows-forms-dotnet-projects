using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Shared.StockLookups;

#region Related declarations

public static class GetNextStockNumberRegistration
{
    public static IServiceCollection AddGetNextStockNumberFeature(this IServiceCollection services) => services.AddTransient<StockLookupsGetNextStockNumberService>();
}

#endregion
