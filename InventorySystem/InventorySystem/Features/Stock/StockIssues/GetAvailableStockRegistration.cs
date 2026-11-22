using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class GetAvailableStockRegistration
{
    public static IServiceCollection AddGetAvailableStockFeature(this IServiceCollection services) => services.AddTransient<StockIssuesGetAvailableStockService>();
}

#endregion
