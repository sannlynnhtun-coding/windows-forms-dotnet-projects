using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class IssueStockRegistration
{
    public static IServiceCollection AddIssueStockFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmStockOut>(sp => new(sp))
        .AddTransient<StockIssuesIssueStockService>();
}

#endregion
