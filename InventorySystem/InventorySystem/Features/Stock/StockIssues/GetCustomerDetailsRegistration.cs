using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class GetCustomerDetailsRegistration
{
    public static IServiceCollection AddGetCustomerDetailsFeature(this IServiceCollection services) => services.AddTransient<StockIssuesGetCustomerDetailsService>();
}

#endregion
