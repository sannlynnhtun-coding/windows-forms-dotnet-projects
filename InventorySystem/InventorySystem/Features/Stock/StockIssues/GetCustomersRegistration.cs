using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class GetCustomersRegistration
{
    public static IServiceCollection AddGetCustomersFeature(this IServiceCollection services) => services.AddTransient<StockIssuesGetCustomersService>();
}

#endregion
