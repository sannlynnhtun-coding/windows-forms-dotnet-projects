using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetStockReceipts;

#region Related declarations

public static class GetStockReceiptsRegistration
{
    public static IServiceCollection AddGetStockReceiptsFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmListStockin>()
        .AddTransient<GetStockReceiptsService>();
}

#endregion
