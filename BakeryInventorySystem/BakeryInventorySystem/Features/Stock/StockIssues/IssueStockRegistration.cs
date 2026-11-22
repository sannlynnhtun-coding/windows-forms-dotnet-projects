using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class IssueStockRegistration
{
    public static IServiceCollection AddIssueStockFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmStockout>()
        .AddTransient<StockIssuesIssueStockService>();
}

#endregion
