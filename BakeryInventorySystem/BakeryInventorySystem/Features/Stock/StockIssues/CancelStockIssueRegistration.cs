using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Stock.StockIssues;

#region Related declarations

public static class CancelStockIssueRegistration
{
    public static IServiceCollection AddCancelStockIssueFeature(this IServiceCollection services) => services.AddTransient<StockIssuesCancelStockIssueService>();
}

#endregion
