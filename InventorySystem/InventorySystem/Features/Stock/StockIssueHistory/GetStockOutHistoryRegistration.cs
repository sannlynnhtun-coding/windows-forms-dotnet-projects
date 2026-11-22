using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockIssueHistory;

#region Related declarations

public static class GetStockOutHistoryRegistration
{
    public static IServiceCollection AddGetStockOutHistoryFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmListStockout>()
        .AddTransient<StockIssueHistoryGetStockOutHistoryService>();
}

#endregion
