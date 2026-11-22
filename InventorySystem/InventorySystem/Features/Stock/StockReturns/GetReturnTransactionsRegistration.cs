using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockReturns;

#region Related declarations

public static class GetReturnTransactionsRegistration
{
    public static IServiceCollection AddGetReturnTransactionsFeature(this IServiceCollection services) => services.AddTransient<StockReturnsGetReturnTransactionsService>();
}

#endregion
