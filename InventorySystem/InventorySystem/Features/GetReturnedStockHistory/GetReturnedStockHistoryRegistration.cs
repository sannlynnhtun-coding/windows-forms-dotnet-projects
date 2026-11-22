using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetReturnedStockHistory;

#region Related declarations

public static class GetReturnedStockHistoryRegistration
{
    public static IServiceCollection AddGetReturnedStockHistoryFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmListReturned>()
        .AddTransient<GetReturnedStockHistoryService>();
}

#endregion
