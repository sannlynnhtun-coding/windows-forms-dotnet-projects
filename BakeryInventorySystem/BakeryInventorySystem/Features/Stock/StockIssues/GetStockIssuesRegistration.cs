using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class GetStockIssuesRegistration
{
    public static IServiceCollection AddGetStockIssuesFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmListStockout>()
        .AddTransient<StockIssuesGetStockIssuesService>();
}

#endregion
